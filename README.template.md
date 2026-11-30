# MyApp

Readme de ejemplo para el proyecto de MyApp

## Requisitos

- SDK de .NET 10

## Preparar el entorno

La primera vez, después de clonar el repositorio ejecutar:

```shell
dotnet tool restore
cp appsettings.example.json appsettings.json
```

Después, rellenar `appsettings.json`.

## Desarrollar

```shell
dotnet r start
```

| Comando | Qué hace |
| --- | --- |
| `dotnet r format` | Da formato al código con CSharpier. |
| `dotnet r lint` | Comprueba el estilo y los analizadores, y compila con las advertencias como errores. |
| `dotnet r test` | Ejecuta las pruebas. |
| `dotnet r start` | Compila y ejecuta el programa. |

Cada advertencia del compilador o de los analizadores es un error, así que `dotnet r lint` tiene que terminar sin errores antes de subir los cambios.

## Compilar el proyecto

```shell
dotnet publish Source --configuration Release --arch x64 --os win -o <carpeta de destino>
```

La publicación incluye `appsettings.example.json` pero no `appsettings.json`, así que una actualización nunca sobrescribe la configuración de una instalación. En una instalación nueva, copia `appsettings.example.json` a `appsettings.json` en la carpeta del programa y rellénalo.

## Estructura

| Carpeta | Contenido |
| --- | --- |
| `Source/Domain` | Tipos del dominio, sin dependencias de las otras capas. |
| `Source/Application` | Casos de uso y puertos que necesitan. |
| `Source/Adapters` | Implementaciones de los puertos y adaptadores que ejecutan los casos de uso. |
| `Source/Resources` | Textos visibles para el usuario, uno por idioma. |
| `Source/Program.cs` | Raíz de composición: carga la configuración y crea los adaptadores y los casos de uso. |
| `Tests/MyApp.Tests` | Pruebas, en carpetas que reflejan las de `Source`. |

## Documentación

- [AGENTS.md](AGENTS.md): normas generales de arquitectura y de código, e índice de skills.
- [Decisiones](docs/decisions/README.md): decisiones tomadas durante el desarrollo.
- [Skill de arquitectura](.agents/skills/hexagonal-architecture/SKILL.md): arquitectura específica y tecnologías utilizadas.
- [Skill de configuración](.agents/skills/settings-and-secrets/SKILL.md): cómo añadir ajustes sin subir secretos.
