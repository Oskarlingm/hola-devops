using Xunit;

public class HomePageTests
{
    [Fact]
    public void Inicio_DebeMostrarHolaMundo()
    {
        var result = HomePage.Get();

        Assert.Contains("<h1>Hola Mundo</h1>", result.ResponseContent!);
    }

    [Fact]
    public void Inicio_DebeResponderConEstado200()
    {
        var result = HomePage.Get();

        Assert.Equal(200, result.StatusCode);
    }

    [Fact]
    public void Inicio_DebeDevolverContenidoHtml()
    {
        var result = HomePage.Get();

        Assert.StartsWith("text/html", result.ContentType!);
    }
}

