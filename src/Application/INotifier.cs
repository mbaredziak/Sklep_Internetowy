namespace SklepInternetowy;

/// <summary>Kanał powiadomień dla klienta (np. e-mail).</summary>
public interface INotifier
{
    /// <summary>Wysyła powiadomienie.</summary>
    /// <param name="to">Adres odbiorcy.</param>
    /// <param name="subject">Temat wiadomości.</param>
    void Send(string to, string subject);
}
