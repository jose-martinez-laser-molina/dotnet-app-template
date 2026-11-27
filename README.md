# Plantilla de aplicación .NET de Láser Molina

Plantilla de `dotnet new` para empezar los programas .NET de Láser Molina con la misma base: arquitectura hexagonal, analizadores estrictos, textos localizados, configuración fuera del repositorio y unas pautas para los agentes de IA.

- Nombre: *Aplicación .NET para programas de Láser Molina*
- Nombre corto: `lm-dotnet`
- Requisito: SDK de .NET 10

## Qué incluye

| Archivo o carpeta | Para qué sirve |
| --- | --- |
| `MyApp.slnx` | Solución con el proyecto del programa y el de pruebas. |
| `Directory.Build.props` | Configuración común a los dos proyectos: .NET 10, todos los analizadores activados (`latest-all`, Meziantou, Roslynator), el estilo de código comprobado al compilar y cada advertencia tratada como error. |
| `Source/MyApp.csproj` | Proyecto de consola del programa. |
| `Source/Program.cs` | Raíz de composición: carga la configuración y es el único sitio que crea los adaptadores y los casos de uso. |
| `Source/AppSettings.cs` | Lee `appsettings.json` de la carpeta del programa. |
| `Source/Resources/Strings.resx`, `Source/Resources/Strings.en.resx` | Textos visibles para el usuario: español (idioma por defecto) e inglés. Al compilar se genera la clase `Strings`. |
| `Source/Domain`, `Source/Application`, `Source/Adapters` | Carpetas de las capas de la arquitectura hexagonal, vacías. Dentro se organizan por categorías y casos de uso, como explica la skill `hexagonal-architecture`. |
| `Tests/MyApp.Tests` | Proyecto de pruebas con xUnit v3. Incluye las pruebas de arquitectura que comprueban la estructura de carpetas de `Source`. |
| `appsettings.example.json` | Ejemplo del archivo de configuración, solo con valores de muestra. El `appsettings.json` real va junto a él, en la raíz, y lo ignora git. |
| `dotnet-tools.json`, `global.json` | Herramientas locales (CSharpier y run-script), los comandos `format`, `lint`, `test` y `start`, y el ejecutor de pruebas (Microsoft.Testing.Platform). |
| `.editorconfig`, `.gitattributes` | Estilo de código, reglas de los analizadores y finales de línea LF. |
| `AGENTS.md` | Pautas para los agentes de IA que se aplican en toda tarea (código, compilación, comandos finales) y el índice de skills. |
| `.agents/skills/` | Skills de los agentes, que se cargan solo cuando la tarea las necesita: arquitectura hexagonal, textos localizados, pruebas, configuración y secretos, base de datos preexistente, mensajes de commit y compactación de commits. |
| `.serena/`, `.vscode/` | Configuración de Serena y de VS Code. |

Al crear un proyecto, `MyApp` se sustituye por su nombre en la solución, en los archivos de proyecto, en los espacios de nombres y en la configuración de Serena.

## Instalar la plantilla

Clona este repositorio e instala la plantilla desde su carpeta:

```shell
git clone 'SRV-EXTRANET$@192.168.35.18:SEMAK-EXTERNOS/DOTNET.git'
dotnet new install ./DOTNET
```

Para comprobar que está instalada:

```shell
dotnet new list lm-dotnet
```

Para actualizarla, trae los cambios con `git pull` y vuelve a instalarla:

```shell
dotnet new uninstall <ruta de la carpeta DOTNET>
dotnet new install <ruta de la carpeta DOTNET>
```

## Crear un proyecto

```shell
dotnet new lm-dotnet -n Ventas
cd Ventas
git init
dotnet tool restore
```

Esto crea la carpeta `Ventas` con la solución `Ventas.slnx`, los proyectos `Source/Ventas.csproj` y `Tests/Ventas.Tests/Ventas.Tests.csproj`, y el espacio de nombres `Ventas`.

Después, crea tu archivo de configuración a partir del ejemplo y comprueba que todo compila, pasa las pruebas y arranca:

```shell
cp appsettings.example.json appsettings.json
dotnet r format
dotnet r lint
dotnet r test
dotnet r start
```

## Comandos

| Comando | Qué hace |
| --- | --- |
| `dotnet r format` | Da formato al código con CSharpier. |
| `dotnet r lint` | Comprueba el estilo y los analizadores, y compila con las advertencias como errores. |
| `dotnet r test` | Ejecuta las pruebas. |
| `dotnet r start` | Compila y ejecuta el programa. |

## Primeros pasos en el proyecto nuevo

1. Cuando el proyecto incorpore una tecnología, una librería o un comando, actualiza la skill que lo cubre en `.agents/skills/` o crea una nueva y añádela al índice de `AGENTS.md`.
2. Completa las pruebas en `Tests/`: pruebas unitarias del dominio y de los casos de uso con puertos falsos escritos a mano, pruebas de arquitectura que comprueben las dependencias entre capas y pruebas de los adaptadores que ejecutan los casos de uso. Las pruebas de la estructura de carpetas ya están incluidas.
3. Desarrolla cada funcionalidad de dentro hacia fuera, como explica la skill `hexagonal-architecture`: el tipo del dominio, el puerto y el caso de uso, la implementación del puerto, el adaptador que ejecuta el caso de uso y, por último, la conexión en `Source/Program.cs`.

## Configuración y textos

- **Configuración.** Cada instalación tiene su propio `appsettings.json`, que no está en el repositorio porque puede contener contraseñas. Va en la raíz del repositorio y, al compilar, se copia a la carpeta del programa. Al publicar solo se incluye `appsettings.example.json`, así que una actualización nunca sobrescribe la configuración de una instalación: en cada instalación nueva, copia el ejemplo a `appsettings.json` y rellénalo. Al añadir un ajuste, ponlo en el tipo de configuración de su adaptador, con un valor de muestra en `appsettings.example.json` y en tu `appsettings.json` local.
- **Textos.** Todo texto que vea el usuario va en `Source/Resources/Strings.resx` y en la traducción de cada idioma, como `Source/Resources/Strings.en.resx`, y se usa desde el código con la clase `Strings`, como `Strings.SettingsErrorMessage`. El código, los comentarios y los mensajes solo para desarrolladores van en inglés.

## Mantener la plantilla

Este repositorio es a la vez la plantilla y un proyecto que compila, así que los cambios se pueden probar con `dotnet r lint`, `dotnet r test` y `dotnet r start` antes de subirlos.

`.template.config/template.json` define la plantilla y los archivos que no se copian a los proyectos nuevos, entre ellos este `README.md`, que describe la plantilla y no el proyecto creado con ella.
