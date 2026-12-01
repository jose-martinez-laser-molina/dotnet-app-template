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
| `README.template.md` | README de ejemplo del proyecto creado. Al crear el proyecto se renombra a `README.md`, en lugar de este archivo, que describe la plantilla. |
| `AGENTS.md` | Pautas para los agentes de IA que se aplican en toda tarea (código, compilación, comandos finales) y el índice de skills. |
| `.agents/skills/` | Skills de los agentes, que se cargan solo cuando la tarea las necesita: arquitectura hexagonal, textos localizados, pruebas, configuración y secretos, registro de decisiones, mensajes de commit y compactación de commits. |
| `docs/decisions/` | Decisiones sobre tecnologías, comportamiento y presentación tomadas durante el desarrollo, un archivo por decisión en `data/`, con un índice en `README.md` que solo lista las vigentes. Empieza vacía; la skill `decisions` explica cómo consultarlas y registrarlas. |
| `.vscode/` | Configuración de VS Code. |

Al crear un proyecto, `MyApp` se sustituye por su nombre en la solución, en los archivos de proyecto, en los espacios de nombres y en el `README.md` del proyecto.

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

## Mantener la plantilla

Este repositorio es a la vez la plantilla y un proyecto que compila, así que los cambios se pueden probar con `dotnet r lint`, `dotnet r test` y `dotnet r start` antes de subirlos.

`.template.config/template.json` define la plantilla y los archivos que no se copian a los proyectos nuevos, entre ellos este `README.md`, que describe la plantilla y no el proyecto creado con ella.
