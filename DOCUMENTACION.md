# Documentación de HashVerifier

Referencia técnica del proyecto, para la versión 2.2.0. Para instalarlo y empezar a usarlo, consulta el [README](README.md). [Read in English](DOCUMENTATION.en.md).

- [Arquitectura](#arquitectura)
- [Algoritmos](#algoritmos)
- [Formatos de checksum](#formatos-de-checksum)
- [Aplicación de escritorio](#aplicación-de-escritorio)
- [Línea de comandos](#línea-de-comandos)
- [API de HashVerifier.Core](#api-de-hashverifiercore)
- [Configuración del proyecto](#configuración-del-proyecto)
- [Compilación](#compilación)
- [Pruebas](#pruebas)
- [Instalador](#instalador)
- [CI y publicación](#ci-y-publicación)
- [Logo e iconos](#logo-e-iconos)

## Arquitectura

La lógica está en una biblioteca sin interfaz. La aplicación y la herramienta de línea de comandos la usan y no dependen entre sí.

| Proyecto | Destino | Función |
|---|---|---|
| `HashVerifier.Core` | `net10.0` | Cálculo de hashes, catálogo de algoritmos y lectura de checksums |
| `HashVerifier.App` | `net10.0-windows` | Aplicación Windows Forms (`HashVerifier.exe`) |
| `HashVerifier.Cli` | `net10.0` | Línea de comandos (`hashverifier-cli.exe`) |
| `HashVerifier.Core.Tests` | `net10.0` | Pruebas de la biblioteca con xUnit |

```text
HashVerifier/
├── .github/workflows/ci.yml      CI y borradores de release
├── assets/                       Capturas de los README
├── docs/images/                  Logo
├── installer/HashVerifier.iss    Script de Inno Setup
├── scripts/
│   ├── build.ps1                 Compilar, probar y publicar
│   ├── generate-icon.py          Generar el logo y el icono
│   └── release-notes.ps1         Extraer las notas de CHANGELOG.md
├── src/
│   ├── HashVerifier.App/
│   ├── HashVerifier.Cli/
│   └── HashVerifier.Core/
├── tests/HashVerifier.Core.Tests/
├── Directory.Build.props         Ajustes comunes y versión
└── global.json                   Versión del SDK
```

### Cómo se calcula un hash

1. `FileHasher` abre el archivo en modo lectura, asíncrono y secuencial. Otros programas pueden leerlo a la vez, pero no escribir en él.
2. Lo lee en bloques de 1 MiB, así que el uso de memoria no depende del tamaño del archivo.
3. `StreamingHash` procesa cada bloque con la implementación que corresponde al algoritmo.
4. El progreso se notifica solo cuando cambia el porcentaje entero.
5. El resultado se compara en tiempo constante con `CryptographicOperations.FixedTimeEquals`.

## Algoritmos

El orden de la tabla es el de la aplicación. Cuando varios algoritmos tienen la misma longitud, la detección elige el primero que admita el sistema.

| Identificador | Nombre | Caracteres | Implementación |
|---|---|---|---|
| `sha224` | SHA-224 | 56 | BouncyCastle |
| `sha256` | SHA-256 | 64 | .NET |
| `sha384` | SHA-384 | 96 | .NET |
| `sha512` | SHA-512 | 128 | .NET |
| `sha512-224` | SHA-512/224 | 56 | BouncyCastle |
| `sha512-256` | SHA-512/256 | 64 | BouncyCastle |
| `sha3-224` | SHA3-224 | 56 | BouncyCastle |
| `sha3-256` | SHA3-256 | 64 | .NET, si el sistema lo admite |
| `sha3-384` | SHA3-384 | 96 | .NET, si el sistema lo admite |
| `sha3-512` | SHA3-512 | 128 | .NET, si el sistema lo admite |
| `blake2s-256` | BLAKE2s-256 | 64 | BouncyCastle |
| `blake2b-256` | BLAKE2b-256 | 64 | BouncyCastle |
| `blake2b-512` | BLAKE2b-512 | 128 | BouncyCastle |
| `blake3` | BLAKE3 | 64 | BouncyCastle |
| `sm3` | SM3 | 64 | BouncyCastle |
| `whirlpool` | Whirlpool | 128 | BouncyCastle |
| `sha1` | SHA-1 | 40 | .NET |
| `ripemd160` | RIPEMD-160 | 40 | BouncyCastle |
| `md5` | MD5 | 32 | .NET |
| `crc32` | CRC32 | 8 | System.IO.Hashing |

- SHA-1, MD5 y CRC32 están marcados como no resistentes a colisiones: la ventana avisa al elegirlos y `algorithms` lo indica.
- CRC32 es la variante IEEE 802.3, la de los ZIP, y se muestra en orden big-endian.
- Los nombres se aceptan sin distinguir mayúsculas ni separadores: `sha256`, `SHA-256` y `Sha_256` son equivalentes.
- También se aceptan los alias `BLAKE2b` (BLAKE2b-512), `BLAKE2s` (BLAKE2s-256) y `RMD160` (RIPEMD-160).

## Formatos de checksum

| Formato | Ejemplo |
|---|---|
| Hash suelto, con o sin espacios | `e3b0c442 98fc1c14 …` |
| GNU, texto o binario | `e3b0c442…  archivo.iso` · `e3b0c442… *archivo.iso` |
| BSD o `--tag` | `SHA256 (archivo.iso) = e3b0c442…` |
| Con prefijo | `sha256:e3b0c442…` |

El hash debe ser hexadecimal, en mayúsculas o minúsculas. Si se pega un texto de varias líneas, solo se usa la primera que no esté vacía.

## Aplicación de escritorio

- **Archivo inicial:** `HashVerifier.exe <archivo>` rellena el campo de **Generar hash**, pero no empieza a calcular. Sirve para **Abrir con** y **Enviar a**.
- **Rutas:** se aceptan entre comillas, como las que copia el Explorador.
- **Arrastrar y soltar:** cada grupo rellena su propio campo. Si se sueltan varios archivos, se usa el primero.
- **Mientras calcula:** solo queda activo **Cancelar**. Cerrar la ventana también cancela.
- **Limpiar** vacía los campos, el resultado y el progreso; no cambia el algoritmo, el idioma ni el tema.
- **Licencias** muestra la licencia y los avisos de terceros, incluidos dentro del ejecutable.
- **GitHub** abre el perfil del autor en el navegador.
- **Ajustes:** no se guarda ninguno. Al abrir, el algoritmo es SHA-256, el idioma es el del sistema o inglés y el tema es el de Windows.

### Elección del algoritmo al verificar

1. Si el hash encaja con el algoritmo seleccionado y no nombra otro, se usa el seleccionado.
2. Si nombra otro algoritmo admitido y la longitud es correcta, se cambia a ese.
3. En los demás casos se cambia al primero que tenga esa longitud.
4. Si ninguno la tiene, se muestra un aviso y no se calcula.

### Temas

Los colores están en `src/HashVerifier.App/Theming/Palette.cs`, con una paleta clara, una oscura y otra para los temas de contraste de Windows. Los controles de esa carpeta se dibujan con la paleta activa, que `Theme.Apply` reparte por la ventana. Los avisos y el selector de archivos son de Windows y no siguen el tema elegido.

### Actualizaciones

Al abrir la ventana, o al pulsar **Buscar actualizaciones**, se descarga el `SHA256SUMS` de la última release publicada. Sus nombres de archivo indican la versión. No se usa la API de GitHub porque limita las consultas por dirección IP. Si la comprobación automática falla, no se muestra nada.

Tras confirmar, se descarga el archivo de la misma arquitectura y se comprueba su SHA-256. Si no coincide, se borra. Después:

- **Instalada** (hay un `unins000.exe` junto al programa): ejecuta el instalador con `/SILENT /RELAUNCH=1`, que actualiza también la línea de comandos y vuelve a abrir la aplicación.
- **Portable:** renombra el ejecutable actual a `.old`, pone el nuevo en su lugar con el mismo nombre y lo abre. La versión nueva borra el `.old`.
- **Compilación de desarrollo:** solo ofrece abrir la página de la release.

El SHA-256 detecta descargas dañadas, pero no sustituye a una firma digital: se publica en la misma release que los archivos. La línea de comandos suelta no se actualiza sola. Una release sin `SHA256SUMS` o con otros nombres de archivo impide la actualización.

### Textos e idiomas

Los textos están en `src/HashVerifier.App/Resources`: `Strings.resx` (inglés, predeterminado) y `Strings.es.resx` (español). Para añadir un idioma hay que crear su `Strings.<código>.resx`, incluirlo en `LanguageOption.All` de `MainForm.cs` y en `SatelliteResourceLanguages` de `Directory.Build.props`.

## Línea de comandos

```text
hashverifier-cli hash <archivo>... [-a <algoritmo>]
hashverifier-cli verify <archivo> <hash> [-a <algoritmo>]
hashverifier-cli check <archivo-checksums> [-a <algoritmo>]
hashverifier-cli algorithms
hashverifier-cli licenses
```

| Opción | Función |
|---|---|
| `-a`, `--algorithm` | Elige el algoritmo |
| `-h`, `--help` | Muestra la ayuda |
| `-v`, `--version` | Muestra la versión |

| Código | Significado |
|---|---|
| `0` | Correcto |
| `1` | Algún hash no coincide |
| `2` | Error de uso o de lectura, o cancelación con Ctrl+C |

- `hash` escribe `hash  archivo`, el formato de `sha256sum`. Si falla un archivo, sigue con los demás y termina con `2`.
- `verify` y `check` usan, por este orden, el algoritmo de `-a`, el que nombre el hash y el que corresponda a su longitud.
- Con `check`, un archivo GNU de BLAKE3 u otro algoritmo que comparta longitud con uno más común necesita `-a`. Por ejemplo: `check B3SUMS -a blake3`.
- `check` busca los archivos en la carpeta del archivo de checksums. Omite las líneas vacías y las que empiezan por `#`; una línea sin nombre de archivo cuenta como error.
- El resumen de `check` y los errores van a la salida de errores. Si hay errores y hashes que no coinciden, el código es `2`.
- Si el propio archivo de checksums no existe, `check` termina con una excepción de .NET sin controlar, no con el código `2`.

## API de HashVerifier.Core

La biblioteca no se publica como paquete; se usa por referencia de proyecto.

| Tipo | Función |
|---|---|
| `FileHasher` | `ComputeAsync` calcula el hash de un archivo o un `Stream`; `VerifyAsync` lo compara con el esperado |
| `HashAlgorithms` | Catálogo: `All`, `Supported`, `Default`, `Get`, `TryParse`, `WithHexLength`, `IsKnownHexLength` |
| `HashAlgorithmInfo` | Datos de un algoritmo: identificador, nombre, tamaño y compatibilidad |
| `HashAlgorithmKind` | Enumeración de los algoritmos |
| `ChecksumEntry` | `TryParse` lee un hash en cualquiera de los formatos admitidos |
| `HashText` | Conversión a hexadecimal, validación y comparación |
| `LicenseTexts` | Licencia y avisos incluidos en la biblioteca |
| `UpdateClient` | Busca la última release y descarga y verifica sus archivos |
| `ReleaseInfo` | Versión y archivos de una release |

```csharp
using HashVerifier.Core;

if (ChecksumEntry.TryParse("sha256:3b6395f4…", out var expected))
{
    var (actual, isMatch) = await FileHasher.VerifyAsync("backup.zip", HashAlgorithmKind.Sha256, expected.Hash);
    Console.WriteLine($"{HashText.ToHex(actual)} {isMatch}");
}
```

`ComputeAsync` y `VerifyAsync` admiten un `IProgress<double>` de 0 a 1 y un `CancellationToken`. Lanzan `PlatformNotSupportedException` si el sistema no admite el algoritmo.

Para añadir un algoritmo hay que incluirlo en `HashAlgorithmKind`, en `HashAlgorithms.All` y, si no lo proporciona .NET, en `StreamingHash.Create`. También hay que actualizar la ayuda de la línea de comandos y las pruebas.

## Configuración del proyecto

| Archivo | Contenido |
|---|---|
| `Directory.Build.props` | Versión, metadatos, idiomas y reglas de compilación comunes. Los avisos son errores |
| `global.json` | SDK 10.0.100, o la versión 10.0 más reciente instalada (`latestFeature`) |
| `.editorconfig` | Estilo de código |

| Dependencia | Versión | Uso |
|---|---|---|
| `BouncyCastle.Cryptography` | 2.6.2 | Algoritmos que .NET no incluye |
| `System.IO.Hashing` | 10.0.0 | CRC32 |
| `xunit` | 2.9.2 | Pruebas |

## Compilación

```powershell
./scripts/build.ps1
./scripts/build.ps1 -Publish -Runtime win-arm64
```

| Parámetro | Por defecto | Función |
|---|---|---|
| `-Configuration` | `Release` | `Debug` o `Release` |
| `-Publish` | Desactivado | Crea los ejecutables y el instalador |
| `-Runtime` | `win-x64` | `win-x64`, `win-x86` o `win-arm64` |
| `-SkipTests` | Desactivado | No ejecuta las pruebas |

Con `-Publish`, los archivos quedan en `artifacts`:

| Archivo | Contenido |
|---|---|
| `HashVerifier-X.Y.Z-<runtime>-setup.exe` | Instalador |
| `HashVerifier-X.Y.Z-<runtime>-portable.exe` | Aplicación en un archivo |
| `hashverifier-cli-X.Y.Z-<runtime>.exe` | Línea de comandos |
| `SHA256SUMS` | Hashes de todos los archivos de esa versión |

Los ejecutables incluyen .NET y no llevan firma digital. La primera vez, el script descarga Inno Setup 6.7.3 desde NuGet a `artifacts/.tools` y comprueba su SHA-256; no hay que instalarlo.

## Pruebas

```powershell
dotnet test HashVerifier.sln --configuration Release
```

Las pruebas cubren la biblioteca:

- Resultados conocidos de los algoritmos y tamaño de cada hash.
- Archivos mayores que el bloque de lectura, progreso y cancelación.
- Lectura de los formatos de checksum y rechazo de entradas no válidas.
- Nombres y detección de algoritmos.
- Presencia de la licencia y los avisos.
- Comparación de versiones, elección del archivo y verificación de las descargas.

La ventana y la línea de comandos no tienen pruebas automáticas.

## Instalador

- Instala la aplicación, la línea de comandos, la licencia y los avisos de terceros.
- Por defecto instala para el usuario actual, sin permisos de administrador. También se puede elegir para todos los usuarios.
- Está en español e inglés y requiere Windows 10 o posterior.
- Crea el acceso del menú Inicio; el icono de escritorio es opcional.
- No modifica el `PATH`.
- `AppId` identifica el programa en las actualizaciones: no debe cambiarse.

## CI y publicación

`.github/workflows/ci.yml` se ejecuta en Windows:

| Evento | Qué hace |
|---|---|
| Push a `master` o pull request hacia `master` | Compila y ejecuta las pruebas |
| Etiqueta `v*` | Además, publica las tres arquitecturas y crea un borrador de release |

1. Cambia `<Version>` en `Directory.Build.props`.
2. Añade a `CHANGELOG.md` una sección con el título exacto `## X.Y.Z - AAAA-MM-DD`. `release-notes.ps1` la usa como descripción, junto con `.github/release-install.md`, y falla si no existe.
3. Actualiza la insignia de versión y los nombres de archivo de los README.
4. Sube el commit y después la etiqueta `vX.Y.Z`. Debe coincidir con `<Version>`: el CI exige nueve ejecutables con ese nombre y `SHA256SUMS`.
5. Revisa el borrador en GitHub y publícalo.

Para ver antes las notas de una versión:

```powershell
./scripts/release-notes.ps1 -Version 2.2.0 -OutFile notes.md
```

## Logo e iconos

`scripts/generate-icon.py` genera `docs/images/logo.svg`, `docs/images/logo.png` y `src/HashVerifier.App/Resources/app.ico`. Necesita Python y Pillow:

```powershell
pip install pillow
python scripts/generate-icon.py
```
