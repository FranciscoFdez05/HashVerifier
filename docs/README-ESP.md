[🇪🇸 Español](README-ESP.md) | [🇬🇧 English](../README.md)

<p align="center">
  <img src="images/logo.png" alt="HashVerifier" width="128">
</p>

<h1 align="center">HashVerifier</h1>

<p align="center">
  <a href="https://github.com/FranciscoFdez05/HashVerifier/releases/latest"><img src="https://img.shields.io/github/v/release/FranciscoFdez05/HashVerifier?label=versi%C3%B3n" alt="Última versión"></a>
  <a href="https://github.com/FranciscoFdez05/HashVerifier/actions/workflows/ci.yml"><img src="https://github.com/FranciscoFdez05/HashVerifier/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <img src="https://img.shields.io/badge/.NET-10-512BD4" alt=".NET 10">
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4" alt="Windows 10 | 11">
  <a href="../LICENSE"><img src="https://img.shields.io/badge/Licencia-MIT-blue" alt="Licencia: MIT"></a>
</p>

HashVerifier calcula y verifica checksums de archivos para confirmar que una descarga o una copia no ha sido alterada ni está corrupta. Se distribuye como aplicación de escritorio para Windows y como herramienta de línea de comandos.

![Ventana principal de HashVerifier](images/main-es.png)

## ✨ Características

- **Algoritmos:** SHA-224/256/384/512, SHA-512/224, SHA-512/256, SHA3-224, SHA3-256/384/512 (si el sistema operativo los admite), BLAKE2s-256, BLAKE2b-256/512, BLAKE3, SM3 y Whirlpool, además de los antiguos SHA-1, RIPEMD-160, MD5 y CRC32.
- **Fluida con archivos grandes:** el cálculo se hace en segundo plano, con barra de progreso y botón **Cancelar**.
- **Acepta el formato que publique cada sitio:** un hash suelto, `sha256:…` o una línea copiada de un archivo `SHA256SUMS` (GNU `hash  archivo` o BSD `SHA256 (archivo) = hash`).
- **Detecta el algoritmo** según la longitud o el prefijo del hash esperado. Varios algoritmos comparten longitud: un hash suelto de 64 caracteres se toma como SHA-256 salvo que antes selecciones otro (por ejemplo, BLAKE3).
- **Arrastrar y soltar** archivos sobre la ventana, o abrir un archivo con `HashVerifier.exe <archivo>`.
- Interfaz en **español e inglés** (sigue el idioma del sistema y se puede cambiar desde la ventana).
- **Herramienta de línea de comandos** para scripts y CI, compatible con `sha256sum -c`.

## 📥 Descarga

Descarga la última versión desde [Releases](https://github.com/FranciscoFdez05/HashVerifier/releases). Todo es autocontenido, así que no hace falta instalar .NET.

| Descarga | Archivo | Descripción |
| :--- | :--- | :--- |
| **Instalador** | `setup.exe` | Acceso directo en el menú Inicio, icono de escritorio opcional y desinstalador. No necesita permisos de administrador. |
| **Portable** | `portable.exe` | Un único archivo que se ejecuta desde cualquier sitio, como un USB, sin instalar nada. |
| **Línea de comandos** | `hashverifier-cli` | Solo la herramienta de línea de comandos. |

Elige `win-x64` para la mayoría de los PC (AMD o Intel de 64 bits), `win-x86` para Windows de 32 bits o `win-arm64` para equipos ARM.

## 🖥️ Uso de la aplicación

**Calcular un hash**
1. Elige el **Algoritmo de hash** (SHA-256 por defecto).
2. Selecciona un archivo con **Examinar…** o arrástralo a la ventana.
3. Pulsa **Calcular**. El hash se muestra y se copia al portapapeles.

**Verificar un archivo**
1. Selecciona el archivo a verificar.
2. Pega el hash esperado (botón **Pegar**). Si corresponde a otro algoritmo, HashVerifier cambia a él automáticamente.
3. Pulsa **Verificar**. El resultado aparece en verde (coinciden) o en rojo (no coinciden).

> CRC32, MD5 y SHA-1 se mantienen por compatibilidad con checksums antiguos, pero no son resistentes a colisiones. Usa SHA-256 o superior siempre que puedas.

## ⌨️ Línea de comandos

```text
hashverifier-cli hash <archivo>... [-a <algoritmo>]          Muestra el hash de cada archivo
hashverifier-cli verify <archivo> <hash> [-a <algoritmo>]    Compara un archivo con un hash esperado
hashverifier-cli check <archivo-checksums> [-a <algoritmo>]  Verifica cada entrada de un archivo *SUMS
hashverifier-cli algorithms                                  Lista los algoritmos disponibles
hashverifier-cli licenses                                    Muestra la licencia y los avisos de terceros
```

```powershell
hashverifier-cli hash ubuntu.iso                       # SHA-256 por defecto
hashverifier-cli verify ubuntu.iso sha256:3a98…        # algoritmo deducido del hash
hashverifier-cli check SHA256SUMS                      # equivalente a `sha256sum -c`
```

Códigos de salida: `0` correcto, `1` los hashes no coinciden, `2` error.

## 🏗️ Compilar desde el código fuente

Requisitos: [SDK de .NET 10](https://dotnet.microsoft.com/download) y Windows (para la aplicación de escritorio).

```powershell
git clone https://github.com/FranciscoFdez05/HashVerifier.git
cd HashVerifier

./scripts/build.ps1                    # restaura, compila y ejecuta las pruebas
./scripts/build.ps1 -Publish           # además genera los ejecutables, la versión portable y el instalador en ./artifacts
dotnet run --project src/HashVerifier.App
```

También puedes abrir `HashVerifier.sln` en Visual Studio 2022 (17.12 o superior).

## 📁 Estructura del proyecto

```text
HashVerifier/
├── src/
│   ├── HashVerifier.Core/    # Cálculo de hashes y lectura de checksums (biblioteca multiplataforma)
│   ├── HashVerifier.App/     # Aplicación de escritorio Windows Forms (recursos en español/inglés)
│   └── HashVerifier.Cli/     # Herramienta de línea de comandos
├── tests/
│   └── HashVerifier.Core.Tests/  # Pruebas con xUnit
├── installer/               # Script de Inno Setup para el instalador de Windows
├── scripts/build.ps1         # Compilar, probar y publicar
├── .github/workflows/ci.yml  # CI y releases automáticas con etiquetas v*
└── docs/                     # README en español y capturas
```

## 🤝 Contribuir

1. Haz un fork del repositorio.
2. Crea una rama (`git checkout -b feature/nueva-funcionalidad`).
3. Comprueba que `./scripts/build.ps1` pasa correctamente.
4. Haz commit y push, y abre un Pull Request.

## 📄 Licencia

[MIT](../LICENSE)

---

**Desarrollado con ❤️ por [Francisco](https://github.com/FranciscoFdez05)**
