# Plantilla de aplicación .NET de Láser Molina

Plantilla de `dotnet new` para empezar los programas .NET de Láser Molina con la misma base: arquitectura hexagonal, analizadores estrictos, textos localizados, configuración fuera del repositorio y unas pautas para los agentes de IA.

- Nombre: *Aplicación .NET para programas de Láser Molina*
- Nombre corto: `lm-dotnet`
- Requisito: SDK de .NET 10

## Qué incluye

| Archivo o carpeta | Para qué sirve |
| --- | --- |
| `MyApp.csproj` | Proyecto de consola en .NET 10 con todos los analizadores activados (`latest-all`, Meziantou, Roslynator), el estilo de código comprobado al compilar y cada advertencia tratada como error. |
| `Program.cs` | Raíz de composición: carga la configuración y es el único sitio que crea los adaptadores y los casos de uso. |
| `AppSettings.cs` | Lee `appsettings.json` de la carpeta del programa. |
| `appsettings.example.json` | Ejemplo del archivo de configuración, solo con valores de muestra. El `appsettings.json` real lo ignora git. |
| `resources/Strings.resx`, `resources/Strings.en.resx` | Textos visibles para el usuario: español (idioma por defecto) e inglés. Al compilar se genera la clase `Strings`. |
| `src/domain`, `src/application`, `src/adapters` | Carpetas de las capas de la arquitectura hexagonal, vacías. |
| `dotnet-tools.json`, `global.json` | Herramientas locales (CSharpier y run-script) y los comandos `format` y `lint`. |
| `.editorconfig`, `.gitattributes` | Estilo de código, reglas de los analizadores y finales de línea LF. |
| `AGENTS.md` | Pautas para los agentes de IA: arquitectura, idioma, pruebas, configuración y secretos, base de datos y compilación. |
| `.serena/`, `.vscode/` | Configuración de Serena y de VS Code. |

Al crear un proyecto, `MyApp` se sustituye por su nombre en el archivo de proyecto, en el espacio de nombres y en la configuración de Serena.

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

Esto crea la carpeta `Ventas` con `Ventas.csproj` y el espacio de nombres `Ventas`.

Después, crea tu archivo de configuración a partir del ejemplo y comprueba que todo compila y arranca:

```shell
cp appsettings.example.json appsettings.json
dotnet r format
dotnet r lint
dotnet run
```

## Comandos

| Comando | Qué hace |
| --- | --- |
| `dotnet r format` | Da formato al código con CSharpier. |
| `dotnet r lint` | Comprueba el estilo y los analizadores, y compila con las advertencias como errores. |
| `dotnet run` | Compila y ejecuta el programa. |

## Primeros pasos en el proyecto nuevo

1. Escribe `specs.md` en la raíz. `AGENTS.md` da pautas generales, sin nombrar tecnologías; `specs.md` dice cómo se aplican en ese proyecto: las tecnologías que usa, la carpeta de cada capa, las herramientas de pruebas y los comandos que hay que ejecutar antes de terminar una tarea.
2. Añade el proyecto de pruebas: pruebas unitarias del dominio y de los casos de uso con puertos falsos escritos a mano, pruebas de arquitectura que comprueben las dependencias entre capas y pruebas de los adaptadores que ejecutan los casos de uso.
3. Desarrolla cada funcionalidad de dentro hacia fuera, como explica `AGENTS.md`: el tipo del dominio, el puerto y el caso de uso, la implementación del puerto, el adaptador que ejecuta el caso de uso y, por último, la conexión en `Program.cs`.

## Configuración y textos

- **Configuración.** Cada instalación tiene su propio `appsettings.json`, que no está en el repositorio porque puede contener contraseñas. Al añadir un ajuste, ponlo en el tipo de configuración de su adaptador, con un valor de muestra en `appsettings.example.json` y en tu `appsettings.json` local.
- **Textos.** Todo texto que vea el usuario va en `resources/Strings.resx` y en la traducción de cada idioma, como `resources/Strings.en.resx`, y se usa desde el código con la clase `Strings`, como `Strings.SettingsErrorMessage`. El código, los comentarios y los mensajes solo para desarrolladores van en inglés.

## Mantener la plantilla

Este repositorio es a la vez la plantilla y un proyecto que compila, así que los cambios se pueden probar con `dotnet r lint` y `dotnet run` antes de subirlos.

`.template.config/template.json` define la plantilla y los archivos que no se copian a los proyectos nuevos, entre ellos este `README.md`, que describe la plantilla y no el proyecto creado con ella.
