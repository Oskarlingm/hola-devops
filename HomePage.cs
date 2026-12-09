using Microsoft.AspNetCore.Http.HttpResults;

public static class HomePage
{
    public static ContentHttpResult Get()
    {
        return TypedResults.Content("""
        <!DOCTYPE html>
        <html lang="es">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>Proyecto Final DevOps - ITLA</title>
            <style>
                body {
                    background: #0f172a;
                    color: white;
                    font-family: Arial, sans-serif;
                    display: grid;
                    place-items: center;
                    min-height: 100vh;
                    margin: 0;
                }
                main {
                    background: #1e293b;
                    padding: 40px;
                    border-radius: 16px;
                    text-align: center;
                    max-width: 85%;
                    box-sizing: border-box;
                }
                h1 { color: #38bdf8; }
                .estado { color: #4ade80; }
                .autor { color: #94a3b8; font-size: 14px; }
            </style>
        </head>
        <body>
            <main>
                <h1>Hola Mundo</h1>
                <h2>Proyecto Final DevOps</h2>
                <p>ASP.NET Core 10 + xUnit + Docker</p>
                <p>GitHub Actions | CI/CD | Render</p>
                <p class="estado">Aplicacion funcionando correctamente</p>
                <hr>
                <p class="autor">Oskarling Moises Mendez Mercedes</p>
                <p class="autor">ITLA - Desarrollo de Software</p>
            </main>
        </body>
        </html>
        """, "text/html; charset=utf-8", statusCode: 200);
    }
}
