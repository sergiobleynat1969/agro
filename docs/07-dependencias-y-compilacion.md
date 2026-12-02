# Compilación histórica de AGRO VRT III

**Autor del programa original: Sergio Bleynat; código publicado bajo [Apache 2.0](../LICENSE).** Las bibliotecas de terceros no incluidas conservan sus licencias y derechos.

Véase [estado verificado de AGRO](ESTADO_ACTUAL.md). Que la fuente esté en GitHub no significa que el código compiló ni que se validó sobre maquinaria.

**El código principal y sus recursos YA ESTÁN EN GITHUB. La compilación no fue verificada aún.**

## Proyecto recuperado

En `software/computadora-vbnet/vrt-iii/` se encuentran los **32 fuentes VB.NET** recuperados, incluidos `Principal.vb`, `Principal.Designer.vb`, `computadora.sln`, `computadora.vbproj`, formularios, `resx`, icono y texturas.

El `computadora.vbproj` declara **31 Compile**, **3 EmbeddedResource** y **21 Content**: la auditoría estática confirma que estos archivos existen. No faltan ni el formulario principal ni los gráficos originales. La presencia de archivos **no demuestra** que el proyecto compile o que sea funcional en equipos reales.

Características originales: **VB.NET Windows Forms, .NET Framework 4.5.1, plataforma x86**, proyecto Visual Studio de época.

## Dependencias recuperadas pero excluidas del repositorio

En `AGRO.rar` se recuperaron **12 DLL históricas** que figuran en referencias del proyecto (DotSpatial, OpenTK, OpenTK.GLControl, SQLite, QuickFont, Triangle, JoyApi y otras). Sus bytes y hashes se conservan en paquete privado separado por derechos de redistribución no resueltos. Ver [inventario de dependencias VRT III](compilacion/DEPENDENCIAS_VRT_III.md).

Se identificó además que la copia histórica de `System.Data.SQLite.dll` importa `MSVCR100.dll`, runtime Visual C++ 2010; debe verificarse su instalación **x86** en Windows. No se subieron drivers, ejecutables de campo ni DLL ajenas.

Los dos certificados `.pfx` referenciados en el `.vbproj` original están deliberadamente ausentes. Los scripts de laboratorio deshabilitan las referencias a firma **en una copia temporal**, no alteran el proyecto preservado.

Dos valores criptográficos TripleDES fueron saneados en `Principal.vb`; la validación de licencias originales puede no funcionar.

## Primer build, solo VM Windows aislada

1. Preparar Windows y Visual Studio/MSBuild compatibles con .NET Framework 4.5.1; no conectar sensores, CAN, motores ni implementos.
2. Conseguir legítimamente las DLL originales desde el paquete privado del autor.
3. Usar `scripts/windows/Test-AGRO-Project.ps1` para auditar referencias y arquitectura.
4. Usar `scripts/windows/Prepare-AGRO-Lab.ps1` para una **copia nueva de laboratorio** con texturas y DLL; compilar allí con `-Build`.
5. Registrar el log de MSBuild y separar errores de herramientas, bibliotecas, código e inicialización del proyecto.
6. Recién después probar con datos sintéticos y simuladores en VM aislada, sin hardware real.

Instrucciones completas: [laboratorio Windows](../scripts/windows/README.md). Los scripts existen en GitHub, pero **no fueron probados aún en Windows**. No se ejecutarán automatizaciones de GitHub Actions.

## Qué sigue fuera de esta variante

- Los **18 proyectos VB.NET de simuladores originales** están inventariados y preservados en paquete privado; el [banco Node.js nuevo](../tools/simulacion-offline/) sí está incorporado.
- Las diez variantes de la computadora no se fusionaron entre sí; VRT III no está demostrado como última versión usada en campo.
- Firmware, esquemáticos y PCB de placas y sensores aún dependen de recuperación y derechos de autores.

**El objetivo inmediato es un build reproducible para investigación, no una versión segura para controlar maquinaria.**
