# Solución al Error de Roslyn

## Problema
Al clonar este repositorio y ejecutar la aplicación, aparece el siguiente error:
```
No se puede encontrar una parte de la ruta de acceso 'C:\Users\Alumno\Source\Repos\Asp.Net_Lab09\DemoApp\bin\roslyn\csc.exe'.
```

## Causa
El error ocurre porque la carpeta `bin\roslyn` no se incluye en el repositorio de Git (está en `.gitignore`) y los archivos del compilador de Roslyn no se copian automáticamente después de clonar.

## Solución

### Opción 1: Compilar el proyecto (Recomendado)
La forma más sencilla es compilar el proyecto desde Visual Studio o usando MSBuild:

```powershell
cd C:\Users\Alumno\Source\Repos\Asp.Net_Lab09
msbuild DemoApp\DemoApp.csproj /t:Build
```

Esto copiará automáticamente los archivos de Roslyn a la carpeta `bin\roslyn`.

### Opción 2: Copiar manualmente los archivos de Roslyn
Si necesitas copiar los archivos manualmente, ejecuta estos comandos en PowerShell:

```powershell
# Crear la carpeta roslyn
New-Item -ItemType Directory -Path "DemoApp\bin\roslyn" -Force

# Copiar los archivos de Roslyn desde el paquete NuGet
Copy-Item -Path "packages\Microsoft.CodeDom.Providers.DotNetCompilerPlatform.2.0.1\tools\Roslyn45\*" `
          -Destination "DemoApp\bin\roslyn\" `
          -Recurse -Force
```

### Opción 3: Restaurar y Compilar
Si acabas de clonar el repositorio, ejecuta:

```powershell
cd C:\Users\Alumno\Source\Repos\Asp.Net_Lab09
dotnet restore
msbuild DemoApp\DemoApp.csproj /t:Build
```

## Verificación
Puedes verificar que los archivos se copiaron correctamente ejecutando:

```powershell
Test-Path "DemoApp\bin\roslyn\csc.exe"
```

Esto debería devolver `True` si los archivos están presentes.

## Nota Importante
Los archivos de la carpeta `bin\roslyn` se regeneran automáticamente durante cada compilación gracias al archivo `.props` del paquete NuGet `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`. No es necesario incluir estos archivos en el control de versiones.
