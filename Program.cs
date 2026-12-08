var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Content("""
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <title>Practica DevOps - ITLA</title>
    <style>
        body {
            background: #0f172a;
            color: white;
            font-family: Arial, sans-serif;
            display: grid;
            place-items: center;
            height: 100vh;
            margin: 0;
        }
        main {
            background: #1e293b;
            padding: 40px;
            border-radius: 16px;
            text-align: center;
        }
        h1 { color: #38bdf8; }
        .estado { color: #4ade80; }
    </style>
</head>
<body>
    <main>
        <h1>Hola Mundo</h1>
        <h2>Practica de Entrega Continua</h2>
        <p>ASP.NET Core + Docker</p>
        <p>ITLA - Desarrollo de Software</p>
        <p class="estado">Aplicacion funcionando correctamente</p>
    </main>
</body>
</html>
""", "text/html; charset=utf-8"));

app.Run();
