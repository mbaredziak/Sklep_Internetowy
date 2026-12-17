#!/usr/bin/env python3
"""Generuje dokumentację API (Markdown) z komentarzy XML (///) projektu SklepInternetowy.

Jak to działa: kompilator C# (opcja GenerateDocumentationFile w src/SklepInternetowy.csproj)
zapisuje komentarze do pliku SklepInternetowy.xml. Ten skrypt zamienia go na pliki .md,
po jednym na typ, plus spis treści w docs/api/README.md.

Użycie (z głównego folderu repozytorium):
    dotnet build src
    python3 tools/generate-docs.py            # sam znajdzie najnowszy SklepInternetowy.xml w src/bin
    python3 tools/generate-docs.py <plik.xml> [folder_wyjściowy]
"""
import glob
import os
import re
import sys
import xml.etree.ElementTree as ET

KEYWORDS = {
    "System.Int32": "int", "System.String": "string", "System.Boolean": "bool",
    "System.Decimal": "decimal", "System.Void": "void", "System.Object": "object",
}
KIND_LABEL = {"class": "Klasa", "enum": "Wyliczenie", "interface": "Interfejs", "exception": "Wyjątek"}
SECTION_TITLES = [("C", "Konstruktory"), ("P", "Właściwości"), ("M", "Metody"), ("F", "Wartości")]


def short_type(name):
    """System.Int32 -> int, SklepInternetowy.Product -> Product, ...{T} -> uproszczone."""
    name = name.strip()
    if name in KEYWORDS:
        return KEYWORDS[name]
    if name.endswith("[]"):
        return short_type(name[:-2]) + "[]"
    m = re.match(r"(.+?)\{(.+)\}$", name)
    if m:
        generic = m.group(1).split(".")[-1].split("`")[0]
        return f"{generic}<{', '.join(short_type(a) for a in split_args(m.group(2)))}>"
    return name.split(".")[-1]


def split_args(text):
    """Dzieli argumenty po przecinkach, ignorując przecinki w {...}."""
    parts, depth, cur = [], 0, ""
    for ch in text:
        depth += ch == "{"
        depth -= ch == "}"
        if ch == "," and depth == 0:
            parts.append(cur)
            cur = ""
        else:
            cur += ch
    return parts + [cur] if cur else parts


def inline(el):
    """Zamienia treść elementu XML (z <see>, <paramref>, <c>) na tekst Markdown."""
    if el is None:
        return ""
    out = el.text or ""
    for ch in el:
        if ch.tag in ("see", "seealso"):
            cref = ch.get("cref", "")
            out += f"`{short_type(cref.split(':', 1)[-1].split('(')[0])}`" if cref else (ch.text or "")
        elif ch.tag == "paramref":
            out += f"`{ch.get('name')}`"
        elif ch.tag == "c":
            out += f"`{ch.text}`"
        elif ch.tag == "para":
            out += "\n\n" + inline(ch)
        else:
            out += inline(ch)
        out += ch.tail or ""
    return re.sub(r"\s+", " ", out).strip() if "\n\n" not in out else out.strip()


def cref_name(cref):
    return short_type(cref.split(":", 1)[-1].split("(")[0])


def parse_members(path):
    root = ET.parse(path).getroot()
    asm = root.findtext("assembly/name", "")
    members = {}
    for m in root.iter("member"):
        kind, _, rest = m.get("name").partition(":")
        members[m.get("name")] = (kind, rest, m)
    return asm, members


def signature(kind, rest, node):
    """Czytelny podpis: nazwa + typy i nazwy parametrów."""
    name = rest.split("(")[0].split(".")[-1]
    if name == "#ctor":
        name = rest.split("(")[0].split(".")[-2]
    if kind not in ("M", "C"):
        return name
    types = []
    if "(" in rest:
        types = [short_type(t) for t in split_args(rest[rest.index("(") + 1:rest.rindex(")")])]
    names = [p.get("name") for p in node.findall("param")]
    if len(types) == len(names):
        args = ", ".join(f"{t} {n}" for t, n in zip(types, names))
    else:
        args = ", ".join(types)
    return f"{name}({args})"


def type_kind(type_name, members):
    if any(k == "F" for k, r, _ in members.values() if r.startswith(type_name + ".")):
        return "enum"
    if re.fullmatch(r"I[A-Z].*", type_name.split(".")[-1]):
        return "interface"
    if type_name.endswith("Exception"):
        return "exception"
    return "class"


def render_type(type_name, members):
    node = members["T:" + type_name][2]
    short = type_name.split(".")[-1]
    kind = type_kind(type_name, members)
    lines = [f"# {short}", "", f"*{KIND_LABEL[kind]}, przestrzeń nazw `{type_name.rsplit('.', 1)[0]}`*", ""]
    lines += [inline(node.find("summary")), ""]
    if node.find("remarks") is not None:
        lines += ["## Uwagi", "", inline(node.find("remarks")), ""]
    own = [(k, r, n) for k, r, n in members.values()
           if k in "CPMF" and r.startswith(type_name + ".") and "." not in r[len(type_name) + 1:].split("(")[0].replace("#ctor", "")]
    for code, title in SECTION_TITLES:
        group = [(k, r, n) for k, r, n in own if (k == "M" and r.split("(")[0].endswith(".#ctor") and code == "C")
                 or (k == code and not (k == "M" and r.split("(")[0].endswith(".#ctor")))]
        if not group:
            continue
        lines += [f"## {title}", ""]
        for k, r, n in sorted(group, key=lambda x: x[1]):
            lines += [f"### `{signature('C' if r.split('(')[0].endswith('#ctor') else k, r, n)}`", ""]
            summ = inline(n.find("summary"))
            if summ == inline(node.find("summary")):  # konstruktor podstawowy dziedziczy opis typu
                summ = "Tworzy obiekt z podanymi parametrami."
            lines += [summ or "*(brak opisu)*", ""]
            params = n.findall("param")
            if params:
                lines += ["| Parametr | Opis |", "|---|---|"] + [f"| `{p.get('name')}` | {inline(p)} |" for p in params] + [""]
            if n.find("returns") is not None:
                lines += [f"**Zwraca:** {inline(n.find('returns'))}", ""]
            exc = n.findall("exception")
            if exc:
                lines += ["**Wyjątki:**", ""] + [f"* `{cref_name(e.get('cref'))}`: {inline(e)}" for e in exc] + [""]
    return short, kind, "\n".join(lines).rstrip() + "\n"


def main():
    if len(sys.argv) > 1:
        xml_path = sys.argv[1]
    else:
        found = sorted(glob.glob("src/bin/**/SklepInternetowy.xml", recursive=True), key=os.path.getmtime)
        if not found:
            sys.exit("Nie znaleziono SklepInternetowy.xml. Najpierw uruchom: dotnet build src")
        xml_path = found[-1]
    out_dir = sys.argv[2] if len(sys.argv) > 2 else "docs/api"
    asm, members = parse_members(xml_path)
    os.makedirs(out_dir, exist_ok=True)
    for old in glob.glob(os.path.join(out_dir, "*.md")):
        os.remove(old)  # usuwa pliki po typach, których już nie ma
    types = sorted(r for k, r, _ in members.values() if k == "T")
    index = []
    for t in types:
        short, kind, text = render_type(t, members)
        with open(os.path.join(out_dir, f"{short}.md"), "w", encoding="utf-8", newline="\n") as f:
            f.write(text)
        summary = inline(members["T:" + t][2].find("summary"))
        first = re.split(r"\.\s+(?=[A-ZĄĆĘŁŃÓŚŹŻ])", summary)[0].rstrip(".")
        index.append((short, kind, first + "."))
    with open(os.path.join(out_dir, "README.md"), "w", encoding="utf-8", newline="\n") as f:
        f.write(f"# Dokumentacja API: {asm}\n\n")
        f.write("Wygenerowana automatycznie z komentarzy `///` w kodzie (`python3 tools/generate-docs.py`). "
                "Nie edytuj tych plików ręcznie: zmieniaj komentarze w `src/` i wygeneruj dokumentację ponownie.\n\n")
        f.write("| Typ | Rodzaj | Opis |\n|---|---|---|\n")
        for short, kind, summ in index:
            f.write(f"| [{short}]({short}.md) | {KIND_LABEL[kind]} | {summ} |\n")
    print(f"Wygenerowano {len(types)} stron w {out_dir} (źródło: {xml_path})")


if __name__ == "__main__":
    main()
