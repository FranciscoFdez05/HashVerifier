<p align="center">
	<a href="README.md"><img src="https://img.shields.io/badge/Espa%C3%B1ol-238636?style=for-the-badge" alt="Español (idioma actual)" /></a>
	<a href="README.en.md"><img src="https://img.shields.io/badge/English-30363D?style=for-the-badge" alt="Read in English" /></a>
</p>

<p align="center">
	<img src="docs/images/logo.svg" alt="Logo de HashVerifier" width="140" />
</p>

<h1 align="center">HashVerifier</h1>

<p align="center">
	<a href="https://github.com/FranciscoFdez05/HashVerifier/releases/latest"><img src="https://img.shields.io/badge/versi%C3%B3n-2.2.0-3DDC97" alt="Versión 2.2.0" /></a>
	<a href="https://github.com/FranciscoFdez05/HashVerifier/actions/workflows/ci.yml"><img src="https://img.shields.io/github/actions/workflow/status/FranciscoFdez05/HashVerifier/ci.yml?branch=master&label=CI&logo=github" alt="Estado del CI" /></a>
	<a href="LICENSE"><img src="https://img.shields.io/badge/licencia-MIT-blue" alt="Licencia MIT" /></a>
</p>

<p align="center">
	<img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4" alt="Windows 10 y 11" />
	<img src="https://img.shields.io/badge/arquitectura-x64%20%7C%20x86%20%7C%20ARM64-6E7681" alt="Arquitecturas x64, x86 y ARM64" />
	<img src="https://img.shields.io/badge/.NET-10-512BD4" alt=".NET 10" />
</p>

HashVerifier calcula y verifica checksums de archivos para confirmar que una descarga o una copia no se ha alterado ni está dañada. Es para quien quiera comprobar sus archivos desde una ventana de Windows o desde la línea de comandos, en scripts y CI.

<p align="center">
	<img src="assets/preview.png" alt="Ventana principal de HashVerifier" width="840" />
</p>

## ✨ Características ✨

- **20 algoritmos**, con SHA-256 por defecto:

| Familia | Algoritmos |
|---|---|
| SHA-2 | SHA-224, SHA-256, SHA-384, SHA-512, SHA-512/224, SHA-512/256 |
| SHA-3 | SHA3-224, SHA3-256, SHA3-384, SHA3-512 |
| BLAKE | BLAKE2s-256, BLAKE2b-256, BLAKE2b-512, BLAKE3 |
| Otros | SM3, Whirlpool |
| Antiguos | SHA-1, RIPEMD-160, MD5, CRC32 |

- **Archivos grandes sin bloqueos:** calcula en segundo plano, con barra de progreso y botón **Cancelar**.
- **Varios formatos de hash:** un hash suelto, `sha256:…` o una línea de un archivo `SHA256SUMS`, tanto GNU (`hash  archivo`) como BSD (`SHA256 (archivo) = hash`).
- **Detección del algoritmo** por el nombre o la longitud del hash esperado.
- **Arrastrar y soltar** archivos sobre la ventana, o abrirlos con `HashVerifier.exe <archivo>`.
- **Interfaz en español e inglés**, según el idioma del sistema y con selector en la ventana.
- **Tema claro y oscuro**, según el de Windows y con un botón para cambiarlo.
- **Actualizaciones desde la ventana:** avisa cuando hay una versión nueva en GitHub y la instala si lo confirmas.
- **Herramienta de línea de comandos** que lee y escribe el formato de `sha256sum`.

## 🖥 Requisitos

**Para usarlo**

- Windows 10 u 11, de 64 bits (x64), de 32 bits (x86) o ARM64.
- No hace falta instalar .NET: va incluido en los ejecutables.
- SHA3-256, SHA3-384 y SHA3-512 dependen del sistema: Windows 11 compilación 25324 o posterior. En los demás, la ventana no los muestra.

**Para compilarlo**

- Windows y el [SDK de .NET 10](https://dotnet.microsoft.com/download) (10.0.100 o una versión 10.0 posterior).
- Opcional: Visual Studio 2026 (18.0) o posterior para abrir `HashVerifier.sln`.

## 📦 Guía de instalación ⚙

Descarga los archivos desde la [última versión](https://github.com/FranciscoFdez05/HashVerifier/releases/latest). Elige `win-x64` para la mayoría de los PC (AMD o Intel de 64 bits), `win-x86` para Windows de 32 bits o `win-arm64` para equipos ARM.

| Descarga | El archivo termina en | Qué es |
|---|---|---|
| Instalador | `-setup.exe` | Aplicación y línea de comandos, con acceso en el menú Inicio y desinstalador |
| Portable | `-portable.exe` | La aplicación en un único archivo, que funciona desde cualquier carpeta o USB |
| Línea de comandos | Empieza por `hashverifier-cli-` | Solo la herramienta de línea de comandos |

### Instalador

1. Descarga `HashVerifier-2.2.0-win-x64-setup.exe`.
2. Ábrelo y sigue los pasos. No necesita permisos de administrador si instalas solo para ti.
3. Si quieres, marca el icono de escritorio.
4. Abre HashVerifier desde el menú Inicio.

### Portable

1. Descarga `HashVerifier-2.2.0-win-x64-portable.exe`.
2. Guárdalo donde quieras y ábrelo.

### Línea de comandos

1. Descarga `hashverifier-cli-2.2.0-win-x64.exe`.
2. Cámbiale el nombre a `hashverifier-cli.exe`.
3. Ábrela desde su carpeta con `.\hashverifier-cli.exe`, o añade la carpeta al `PATH`. El instalador tampoco modifica el `PATH`.

### Compilar desde el código

```powershell
git clone https://github.com/FranciscoFdez05/HashVerifier.git
cd HashVerifier
./scripts/build.ps1
dotnet run --project src/HashVerifier.App
```

`build.ps1` restaura, compila y ejecuta las pruebas. Con `-Publish` también crea en `artifacts` los ejecutables y el instalador.

## 📋 Guía de uso 🕹

### Calcular un hash

1. Elige el **Algoritmo de hash**.
2. Selecciona un archivo con **Examinar…** o arrástralo a **Generar hash**.
3. Pulsa **Calcular**. El hash aparece en la ventana y se copia al portapapeles.

### Verificar un archivo

1. Selecciona el archivo con **Examinar…** o arrástralo a **Verificar archivo**.
2. Escribe el hash esperado o usa **Pegar**. Si es de otro algoritmo, HashVerifier cambia a él.
3. Pulsa **Verificar**. El resultado sale en verde si coinciden y en rojo si no.

### Ajustes

| Ajuste | Por defecto | Opciones |
|---|---|---|
| **Algoritmo de hash** | SHA-256 | Los admitidos por el sistema |
| **Idioma** | El del sistema; inglés si no es español | English, Español |
| **Tema** | El de Windows | Claro, oscuro |

Los ajustes no se guardan al cerrar la ventana.

### Línea de comandos

| Orden | Qué hace |
|---|---|
| `hash <archivo>...` | Muestra el hash de cada archivo |
| `verify <archivo> <hash>` | Compara un archivo con un hash esperado |
| `check <archivo-checksums>` | Verifica cada entrada de un archivo de checksums |
| `algorithms` | Lista los algoritmos |
| `licenses` | Muestra la licencia y los avisos de terceros |

```powershell
hashverifier-cli hash backup.zip
hashverifier-cli hash backup.zip -a blake3
hashverifier-cli verify backup.zip sha256:3b6395f4c57e214c81c4347a499ced9df5a45aef494dbd076a302a96dc9aa3ec
hashverifier-cli check SHA256SUMS
```

`-a` elige el algoritmo. Sin él, `hash` usa SHA-256, y `verify` y `check` lo deducen del hash. Los códigos de salida son `0` (correcto), `1` (no coincide) y `2` (error). Los mensajes están en inglés.

### Limitaciones

- CRC32, MD5 y SHA-1 no son resistentes a colisiones: están para comprobar checksums antiguos. Usa SHA-256 o superior cuando puedas.
- Varios algoritmos comparten longitud. Un hash suelto de 64 caracteres se toma como SHA-256 salvo que elijas antes otro, por ejemplo BLAKE3.
- La ventana trabaja con un archivo cada vez. Si arrastras varios, usa el primero.

### Problemas frecuentes

| Problema | Solución |
|---|---|
| Windows avisa al abrir el programa | Los ejecutables no llevan firma digital. Compara su hash con el archivo `SHA256SUMS` de la versión |
| No coincide un hash que debería ser correcto | Comprueba el algoritmo; puede ser otro de la misma longitud |
| «El hash esperado no es hexadecimal válido» | Copia el hash completo, sin texto añadido |
| Faltan algoritmos SHA-3 en la lista | Tu versión de Windows no los admite |
| Error al leer el archivo | Ciérralo en los programas que lo estén usando y revisa sus permisos |
| No se puede actualizar | Revisa la conexión y que puedas escribir en la carpeta del portable, o descarga la versión nueva a mano |

### Documentación

- [Documentación completa](DOCUMENTACION.md)
- [Historial de cambios](CHANGELOG.md)

## 🤝 Contribuciones 🤝

1. Haz un fork del repositorio.
2. Crea una rama: `git checkout -b feature/nueva-funcionalidad`.
3. Haz los cambios y comprueba que `./scripts/build.ps1` termina sin errores. Compila con los avisos como errores y ejecuta las pruebas.
4. Haz commit, sube la rama y abre un pull request.

Para informar de un fallo, abre una [incidencia](https://github.com/FranciscoFdez05/HashVerifier/issues).

### Publicar una versión

1. Actualiza `<Version>` en `Directory.Build.props`, la insignia de versión y los nombres de archivo de los dos README, y añade la sección `## X.Y.Z - AAAA-MM-DD` a `CHANGELOG.md`.
2. Sube una etiqueta `vX.Y.Z`. El CI compila las tres arquitecturas y crea un borrador de release.
3. Revisa el borrador y publícalo a mano.

## 📜 Licencia

HashVerifier se distribuye con [licencia MIT](LICENSE). Incluye BouncyCastle.Cryptography y componentes de .NET, cuyos avisos están en [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

---

<p align="center">Developed with ❤ by <a href="https://github.com/FranciscoFdez05">Francisco</a></p>
