namespace SklepInternetowy;

/// <summary>Powiadomienia wypisywane w konsoli. Używane w demonstracji zamiast prawdziwego serwera e-mail.</summary>
public class ConsoleNotifier : INotifier
{
    /// <inheritdoc />
    public void Send(string to, string subject) =>
        Console.WriteLine($"[E-MAIL do {to}] {subject}");
}
