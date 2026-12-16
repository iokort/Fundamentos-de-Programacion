<div align="center">
  <a href="https://iokort.com"><img src="https://iokort.com/media/img/iokort" alt="ioKort" width="440"></a>
</div>

# Fundamentos de Programación

[![Validación C#](https://github.com/iokort/Fundamentos-de-Programacion/actions/workflows/validar-ejercicios.yml/badge.svg)](https://github.com/iokort/Fundamentos-de-Programacion/actions/workflows/validar-ejercicios.yml)
[![Lenguaje: C#](https://img.shields.io/badge/C%23-.NET%2010-512BD4)](https://dotnet.microsoft.com/)
[![Ejercicios: 50](https://img.shields.io/badge/Ejercicios-50-009D81)](EJERCICIOS.md)
[![Licencia ioKort](https://img.shields.io/badge/Licencia-ioKort-555555)](../LICENSE)

Repositorio de práctica de programación en C#, con 50 ejercicios de lógica, estructuras condicionales y ciclos, ordenados de menor a mayor dificultad.

## Documentación

| Archivo | Contenido |
| --- | --- |
| [Índice](INDICE.md) | Acceso directo a los 50 ejercicios. |
| [Ejercicios](EJERCICIOS.md) | Enunciados completos y tablas, en una sola lista. |
| [Reglas](RULES.md) | Convenciones para resolver y organizar los ejercicios. |
| [Contribuciones](CONTRIBUTING.md) | Cómo participar y enviar cambios. |
| [Código de conducta](CODE_OF_CONDUCT.md) | Normas de convivencia. |
| [Seguridad](SECURITY.md) | Reporte responsable de vulnerabilidades. |
| [Accesibilidad](ACCESSIBILITY.md) | Criterios de acceso y reporte de barreras. |
| [Soporte](SUPPORT.md) | Ayuda técnica y canales de reporte. |
| [Citación](../CITATION.cff) | Datos para citar el repositorio. |
| [Responsable del código](CODEOWNERS) | Responsable de las revisiones. |
| [Licencia](../LICENSE) | Condiciones de uso del material propio. |

## Primeros pasos

Requisitos: Git y SDK de .NET 10.

```bash
git clone https://github.com/iokort/Fundamentos-de-Programacion.git
cd Fundamentos-de-Programacion
```

Consulta el [índice](INDICE.md), elige un ejercicio y desarrolla su solución en un archivo C# independiente. Cuando exista un archivo de aplicación C# compatible con el SDK, puede ejecutarse con `dotnet run --file ruta/al/archivo.cs` y compilarse con `dotnet build ruta/al/archivo.cs`.

## Validación automática

El [workflow de GitHub Actions](https://github.com/iokort/Fundamentos-de-Programacion/actions/workflows/validar-ejercicios.yml) utiliza .NET 10 y compila individualmente los archivos `.cs` registrados en Git al recibir cambios en `master` o pull requests hacia esa rama. También permite ejecución manual.

La compilación no verifica por sí sola que las respuestas sean correctas. La validación falla si no encuentra archivos C# o si alguno presenta errores de compilación. El resumen de GitHub Actions indica cuántos archivos se compilaron correctamente y cuántos fallaron.

## Autor

Kurt Cobain Vázquez Sánchez · [ioKort](https://iokort.com)


---

<div align="center">

<code>@2026 - iokort - Kurt Cobain Vazquez S.</code>

</div>
