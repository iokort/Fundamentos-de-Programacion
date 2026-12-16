<div align="center">
  <a href="https://iokort.com"><img src="https://iokort.com/media/img/iokort" alt="ioKort" width="440"></a>
</div>

<h1 align="center">Fundamentos de Programación</h1>

<p align="center">
  <a href="https://github.com/iokort/Fundamentos-de-Programacion/actions/workflows/validar-ejercicios.yml"><img src="https://github.com/iokort/Fundamentos-de-Programacion/actions/workflows/validar-ejercicios.yml/badge.svg" alt="Validación C#"></a>
  <a href="https://dotnet.microsoft.com/"><img src="https://img.shields.io/badge/C%23-.NET%2010-512BD4" alt="Lenguaje: C#"></a>
  <a href="EJERCICIOS.md"><img src="https://img.shields.io/badge/Ejercicios-50-009D81" alt="Ejercicios: 50"></a>
  <a href="../LICENSE"><img src="https://img.shields.io/badge/Licencia-ioKort-555555" alt="Licencia ioKort"></a>
</p>

<p align="justify">Repositorio de práctica de programación en C#, con 50 ejercicios de lógica, estructuras condicionales y ciclos, ordenados de menor a mayor dificultad.</p>

<h2 align="center">Documentación</h2>

<div align="center">
<table>
  <thead>
    <tr><th align="center">Archivo</th><th align="center">Contenido</th></tr>
  </thead>
  <tbody>
    <tr><td align="center"><a href="INDICE.md">Índice</a></td><td align="center">Acceso directo a los 50 ejercicios.</td></tr>
    <tr><td align="center"><a href="EJERCICIOS.md">Ejercicios</a></td><td align="center">Enunciados completos y tablas, en una sola lista.</td></tr>
    <tr><td align="center"><a href="RULES.md">Reglas</a></td><td align="center">Convenciones para resolver y organizar los ejercicios.</td></tr>
    <tr><td align="center"><a href="CONTRIBUTING.md">Contribuciones</a></td><td align="center">Cómo participar y enviar cambios.</td></tr>
    <tr><td align="center"><a href="CODE_OF_CONDUCT.md">Código de conducta</a></td><td align="center">Normas de convivencia.</td></tr>
    <tr><td align="center"><a href="SECURITY.md">Seguridad</a></td><td align="center">Reporte responsable de vulnerabilidades.</td></tr>
    <tr><td align="center"><a href="ACCESSIBILITY.md">Accesibilidad</a></td><td align="center">Criterios de acceso y reporte de barreras.</td></tr>
    <tr><td align="center"><a href="SUPPORT.md">Soporte</a></td><td align="center">Ayuda técnica y canales de reporte.</td></tr>
    <tr><td align="center"><a href="../CITATION.cff">Citación</a></td><td align="center">Datos para citar el repositorio.</td></tr>
    <tr><td align="center"><a href="CODEOWNERS">Responsable del código</a></td><td align="center">Responsable de las revisiones.</td></tr>
    <tr><td align="center"><a href="../LICENSE">Licencia</a></td><td align="center">Condiciones de uso del material propio.</td></tr>
  </tbody>
</table>
</div>

<h2 align="center">Primeros pasos</h2>

<p align="justify">Para abrir la aplicación de Windows Forms, usa Visual Studio con desarrollo de escritorio de .NET y el paquete de destino de .NET Framework 4.8.1. Para los ejercicios independientes, utiliza el SDK de .NET 10.</p>

```bash
git clone https://github.com/iokort/Fundamentos-de-Programacion.git
cd Fundamentos-de-Programacion
```

<p align="justify">Consulta el <a href="INDICE.md">índice</a>, elige un ejercicio y desarrolla su solución en un archivo C# independiente. Cuando exista un archivo de aplicación C# compatible con el SDK, puede ejecutarse con <code>dotnet run --file ruta/al/archivo.cs</code> y compilarse con <code>dotnet build ruta/al/archivo.cs</code>.</p>

<h2 align="center">Validación automática</h2>

<p align="justify">El <a href="https://github.com/iokort/Fundamentos-de-Programacion/actions/workflows/validar-ejercicios.yml">flujo de GitHub Actions</a> compila <code>Fundamentos.csproj</code> en Windows con MSBuild. Después comprueba con .NET 10 cada archivo C# independiente que no esté incluido en el proyecto.</p>

<p align="justify">La validación se ejecuta al subir cambios a <code>master</code>, al abrir o actualizar un pull request hacia esa rama y de forma manual. El resumen distingue la compilación de Windows Forms de los ejercicios independientes. Para verificar las respuestas, prueba las entradas y salidas de cada ejercicio.</p>

<h2 align="center">Autor</h2>

<p align="center">Kurt Cobain Vázquez Sánchez · <a href="https://iokort.com">ioKort</a></p>


---

<div align="center">

<code>@2026 - iokort - Kurt Cobain Vazquez S.</code>

</div>
