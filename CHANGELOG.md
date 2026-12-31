# Changelog

## 2.2.0 - 2026-12-31

### Cambiado

- Nuevo diseño de la ventana: tarjetas, campos y botones con esquinas redondeadas, y las acciones principales (**Calcular** y **Verificar**) destacadas en color. Los enlaces de la barra inferior ya no van subrayados y se resaltan al pasar el ratón.
- Los desplegables se abren con esquinas redondeadas y marcan la opción elegida. En el de algoritmos, unas líneas separan las familias.
- Los archivos de la descarga ya no llevan una «v» delante de la versión: `HashVerifier-2.2.0-win-x64-setup.exe` en lugar de `HashVerifier-v2.1.0-win-x64-setup.exe`. Si los descargas con un script, cambia el nombre. El título de la ventana también muestra la versión sin «v».

### Añadido

- Tema claro y oscuro. Al abrir se usa el de Windows, y el botón del sol o la luna, arriba a la derecha, lo cambia. Con un tema de contraste de Windows se respetan sus colores.
- Actualizaciones desde la ventana: al abrirse, HashVerifier comprueba si hay una versión nueva en GitHub. Si la hay, el enlace **Buscar actualizaciones** de la barra inferior pasa a ser **Actualizar a X.Y.Z**: descarga el instalador o el portable, comprueba su SHA-256, lo aplica y vuelve a abrir el programa. Siempre pide confirmación antes de descargar.
- Enlace **GitHub** en la barra inferior, que abre el perfil del autor.

## 2.1.0 - 2026-12-23

### Cambiado

- Los algoritmos aparecen ordenados por familias (SHA-2, SHA-3, BLAKE y otros), con los antiguos (SHA-1, RIPEMD-160, MD5 y CRC32) al final. SHA-256 sigue siendo el predeterminado.
- La herramienta de línea de comandos lleva el icono de HashVerifier, y las propiedades de los archivos muestran la descripción, la versión y el autor (FranciscoFdez05).
- La lista de algoritmos se despliega completa, sin barra de desplazamiento.
- El hash generado y el esperado usan la misma letra que el resto de la ventana. Antes se mostraban con una fuente distinta (Consolas).
- La aplicación en un único archivo pasa a llamarse `HashVerifier-v2.1.0-win-x64-portable.exe`. Es un solo archivo que funciona sin instalar nada, tampoco .NET. En la v2.0.0 era `HashVerifier-2.0.0-win-x64.exe`.

### Añadido

- 12 algoritmos nuevos, en la aplicación y en la línea de comandos: SHA-224, SHA-512/224, SHA-512/256, SHA3-224, BLAKE2s-256, BLAKE2b-256, BLAKE2b-512, BLAKE3, SM3, Whirlpool, RIPEMD-160 y CRC32.
- Instalador (`HashVerifier-v2.1.0-win-x64-setup.exe`): incluye .NET, no necesita permisos de administrador, crea el acceso en el menú Inicio y, si quieres, un icono en el escritorio. También instala la herramienta de línea de comandos y se puede desinstalar desde Windows.
- Versiones para Windows de 32 bits (`win-x86`) y para equipos ARM (`win-arm64`), además de la de 64 bits (`win-x64`). Las tres tienen instalador, portable y línea de comandos.
- Se reconocen las líneas de checksum con una barra en el nombre del algoritmo, como `SHA512/256 (archivo) = …`. Antes se rechazaban como hash no válido.
- Enlace «Licencias» en la barra inferior de la ventana y orden `hashverifier-cli licenses`: muestran la licencia del programa y los avisos de las bibliotecas que incluye.
- Aviso al elegir CRC32: solo sirve para detectar daños accidentales, no manipulaciones.

### Corregido

- Las líneas `BLAKE2b (archivo) = …`, como las que genera `b2sum --tag`, ya se verifican con BLAKE2b. Antes se comparaban con SHA-512 por tener la misma longitud, y el resultado era siempre que no coincidían.
- Lo mismo ocurría con las líneas `RMD160 (archivo) = …`, que se comparaban con SHA-1 en lugar de RIPEMD-160.
- La documentación indicaba dos licencias distintas. HashVerifier se distribuye con licencia MIT, como dice el archivo `LICENSE`.
