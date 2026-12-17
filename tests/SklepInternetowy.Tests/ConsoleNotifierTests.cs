namespace SklepInternetowy.Tests;

public class ConsoleNotifierTests
{
    [Fact]
    public void Send_WritesRecipientAndSubjectToConsole()
    {
        // Arrange
        var originalOut = Console.Out;
        var writer = new StringWriter();
        Console.SetOut(writer);
        var notifier = new ConsoleNotifier();

        try
        {
            // Act
            notifier.Send("jan@example.com", "Temat");
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        // Assert
        Assert.Equal("[E-MAIL do jan@example.com] Temat" + Environment.NewLine, writer.ToString());
    }
}
