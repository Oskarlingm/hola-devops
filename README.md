# Proyecto Final DevOps - ITLA

Aplicacion web Hola Mundo desarrollada con C# y ASP.NET Core 10, utilizando un pipeline de integracion y entrega continua.

## Autor

Oskarling Moises Mendez Mercedes

## Tecnologias utilizadas

- C# y ASP.NET Core 10
- xUnit
- Git y GitHub
- GitHub Actions
- Docker y Docker Hub
- Render

## Automatizacion CI/CD

Cada push a la rama main ejecuta:

1. Configuracion del entorno .NET 10.
2. Instalacion de dependencias.
3. Ejecucion de pruebas unitarias.
4. Construccion de la imagen Docker.
5. Publicacion de la imagen en Docker Hub.
6. Despliegue automatico en Render.

Si alguna prueba falla, el proceso se detiene antes del despliegue.

## Pruebas unitarias

Se incluyen tres pruebas que verifican:

- El contenido Hola Mundo.
- El codigo de respuesta HTTP 200.
- El tipo de contenido HTML.

Para ejecutar las pruebas:

    dotnet test tests/HolaDevOps.Tests.csproj

## Ejecutar con Docker

    docker pull oskarlingm/hola-devops:latest
    docker run --rm -p 8085:8080 oskarlingm/hola-devops:latest

Abrir http://localhost:8085

## Enlaces

- [Aplicacion en produccion](https://oskarlingm-hola-devops.onrender.com)
- [Docker Hub](https://hub.docker.com/r/oskarlingm/hola-devops)
- [GitHub Actions](https://github.com/Oskarlingm/hola-devops/actions)
