namespace SklepInternetowy.Tests.Helpers;

/// <summary>Wysłane powiadomienie zapamiętane przez <see cref="FakeNotifier"/>.</summary>
public record SentMessage(string To, string Subject);

/// <summary>Atrapa <see cref="INotifier"/>: zamiast wysyłać e-mail, zapamiętuje, co zostało wysłane.</summary>
public class FakeNotifier : INotifier
{
    public List<SentMessage> Sent { get; } = new();

    public void Send(string to, string subject) => Sent.Add(new SentMessage(to, subject));
}
