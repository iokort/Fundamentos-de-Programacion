# Guía práctica — Windows Forms y C#

Abre `Fundamentos.slnx` en Visual Studio con Desarrollo de escritorio de .NET y el paquete de destino .NET Framework 4.8.1. Pulsa F5. El menú abre una ventana independiente por ejercicio. Las clases de lógica están vacías de soluciones.

## Flujo de trabajo
1. Abre la clase de lógica y lee el enunciado original. Identifica entradas, salidas y restricciones.
2. Abre el formulario vacío con Shift+F7. Abre el cuadro de herramientas (Ctrl+Alt+X) y Propiedades (F4). Arrastra los controles indicados en la guía de cada ejercicio.
3. Para cada control configura `(Name)` como se indica y `Text` para el texto visible. Usa `Label` para identificar entradas, `TextBox` para capturarlas y `Button` para ejecutar. Ordena los controles con `TabIndex` y ajusta sus tamaños en el diseñador.
4. Haz doble clic en el botón Ejecutar para crear su evento `Click`. Lee `.Text`, valida con `int.TryParse`, `decimal.TryParse` o `double.TryParse` según corresponda; para listas usa `.Lines`. Si hay errores, muestra un mensaje con `MessageBox.Show` y detén el evento.
5. Define tú mismo el método `Resolver` en la clase de lógica: elige parámetros y tipo de retorno. Implementa el algoritmo allí, no en el diseñador. Desde el evento crea una instancia de la clase (importa `Fundamentos.Logica`), llama al método y muestra el resultado.
6. Agrega opcionalmente botones `limpiar` y `volver`, con eventos Click que limpien los campos y cierren el formulario mediante `Close()`, respectivamente. La X de la ventana también permite regresar al menú.
7. Ejecuta F5 y prueba los casos indicados. Guarda y ejecuta `Commit.bat` para registrar avances; el push es opcional.

## Índice
- [01 — Mayor de 100](#ejercicio-01)
- [02 — Valor absoluto](#ejercicio-02)
- [03 — Mayor o menor](#ejercicio-03)
- [04 — Vocal](#ejercicio-04)
- [05 — Validar S](#ejercicio-05)
- [06 — Nombre diez veces](#ejercicio-06)
- [07 — Serie descendente](#ejercicio-07)
- [08 — Serie negativa](#ejercicio-08)
- [09 — Serie ascendente negativa](#ejercicio-09)
- [10 — Múltiplos de cinco](#ejercicio-10)
- [11 — Pares hasta N](#ejercicio-11)
- [12 — Orden ascendente](#ejercicio-12)
- [13 — Suma o resta](#ejercicio-13)
- [14 — Aumento 45%](#ejercicio-14)
- [15 — Descuento electrodomésticos](#ejercicio-15)
- [16 — Aumento salarial](#ejercicio-16)
- [17 — Promedio parcial](#ejercicio-17)
- [18 — Signo](#ejercicio-18)
- [19 — Mayor de tres](#ejercicio-19)
- [20 — Parejas iguales](#ejercicio-20)
- [21 — Camisas](#ejercicio-21)
- [22 — Día semanal](#ejercicio-22)
- [23 — Potencias](#ejercicio-23)
- [24 — Suma descendente](#ejercicio-24)
- [25 — Suma de pares](#ejercicio-25)
- [26 — Media de voltajes](#ejercicio-26)
- [27 — Salario semanal](#ejercicio-27)
- [28 — Horas dobles](#ejercicio-28)
- [29 — Descuento artículo](#ejercicio-29)
- [30 — Manzanas](#ejercicio-30)
- [31 — Viaje escolar](#ejercicio-31)
- [32 — Utilidades](#ejercicio-32)
- [33 — Categoría laboral](#ejercicio-33)
- [34 — Hospital](#ejercicio-34)
- [35 — Llamadas](#ejercicio-35)
- [36 — Operaciones numéricas](#ejercicio-36)
- [37 — Calculadora](#ejercicio-37)
- [38 — Jubilación](#ejercicio-38)
- [39 — Medicina](#ejercicio-39)
- [40 — Horas extras escalonadas](#ejercicio-40)
- [41 — Contar vocales](#ejercicio-41)
- [42 — Contar signos](#ejercicio-42)
- [43 — Clasificar ventas](#ejercicio-43)
- [44 — Serie armónica](#ejercicio-44)
- [45 — Serie de potencias](#ejercicio-45)
- [46 — Tablas de multiplicar](#ejercicio-46)
- [47 — Promedios de alumnos](#ejercicio-47)
- [48 — Retiro](#ejercicio-48)
- [49 — Complementaria](#ejercicio-49)
- [50 — Promedios de grupos](#ejercicio-50)

## Ejercicio 01
**Mayor de 100** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-01) · [Clase](Logica/Decena_01/Ejercicio_01.cs) · [Vista](Vistas/Decena_01/Ejercicio_01Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Número` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: if; mostrar mensaje solo cuando corresponda. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_01.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 99,100,101. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 02
**Valor absoluto** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-02) · [Clase](Logica/Decena_01/Ejercicio_02.cs) · [Vista](Vistas/Decena_01/Ejercicio_02Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Número` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Comparar signo y obtener magnitud. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_02.Resolver` y muestra el resultado en `salida`.
4. Pruebas: −5,0,5. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 03
**Mayor o menor** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-03) · [Clase](Logica/Decena_01/Ejercicio_03.cs) · [Vista](Vistas/Decena_01/Ejercicio_03Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Número` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: if/else; respetar el caso de igualdad del enunciado. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_03.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 99,100,101. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 04
**Vocal** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-04) · [Clase](Logica/Decena_01/Ejercicio_04.cs) · [Vista](Vistas/Decena_01/Ejercicio_04Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Letra` y un `TextBox` con `(Name)=entrada1`. Configura `MaxLength=1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Comparar caracteres; decidir mayúsculas. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_04.Resolver` y muestra el resultado en `salida`.
4. Pruebas: a,b,E. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 05
**Validar S** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-05) · [Clase](Logica/Decena_01/Ejercicio_05.cs) · [Vista](Vistas/Decena_01/Ejercicio_05Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Carácter` y un `TextBox` con `(Name)=entrada1`. Configura `MaxLength=1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Comparar con las dos opciones permitidas. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_05.Resolver` y muestra el resultado en `salida`.
4. Pruebas: S,s,x. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 06
**Nombre diez veces** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-06) · [Clase](Logica/Decena_01/Ejercicio_06.cs) · [Vista](Vistas/Decena_01/Ejercicio_06Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Nombre` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: for con contador; agregar una línea por vuelta. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_06.Resolver` y muestra el resultado en `salida`.
4. Pruebas: Ana. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 07
**Serie descendente** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-07) · [Clase](Logica/Decena_01/Ejercicio_07.cs) · [Vista](Vistas/Decena_01/Ejercicio_07Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - No agregues campos de entrada: los datos están definidos en el enunciado.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: for descendente; incluir extremos. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_07.Resolver` y muestra el resultado en `salida`.
4. Pruebas: Verificar 100 y 0. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 08
**Serie negativa** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-08) · [Clase](Logica/Decena_01/Ejercicio_08.cs) · [Vista](Vistas/Decena_01/Ejercicio_08Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - No agregues campos de entrada: los datos están definidos en el enunciado.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: for descendente; revisar signo. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_08.Resolver` y muestra el resultado en `salida`.
4. Pruebas: Verificar −1 y −100. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 09
**Serie ascendente negativa** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-09) · [Clase](Logica/Decena_01/Ejercicio_09.cs) · [Vista](Vistas/Decena_01/Ejercicio_09Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - No agregues campos de entrada: los datos están definidos en el enunciado.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: for ascendente. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_09.Resolver` y muestra el resultado en `salida`.
4. Pruebas: Verificar −100 y 0. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 10
**Múltiplos de cinco** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-10) · [Clase](Logica/Decena_01/Ejercicio_10.cs) · [Vista](Vistas/Decena_01/Ejercicio_10Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - No agregues campos de entrada: los datos están definidos en el enunciado.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: for con incremento de cinco. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_10.Resolver` y muestra el resultado en `salida`.
4. Pruebas: Verificar 0 y 100. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 11
**Pares hasta N** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-11) · [Clase](Logica/Decena_02/Ejercicio_11.cs) · [Vista](Vistas/Decena_02/Ejercicio_11Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=N` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: for con paso de dos; definir límite impar. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_11.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 0,5,6. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 12
**Orden ascendente** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-12) · [Clase](Logica/Decena_02/Ejercicio_12.cs) · [Vista](Vistas/Decena_02/Ejercicio_12Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Número 1` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Número 2` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Comparar y ordenar sin perder valores. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_12.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 2 y 1; iguales. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 13
**Suma o resta** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-13) · [Clase](Logica/Decena_02/Ejercicio_13.cs) · [Vista](Vistas/Decena_02/Ejercicio_13Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Número 1` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Número 2` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: if/else; decidir operación según comparación. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_13.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 5 y 2; 2 y 5. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 14
**Aumento 45%** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-14) · [Clase](Logica/Decena_02/Ejercicio_14.cs) · [Vista](Vistas/Decena_02/Ejercicio_14Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Sueldo` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: decimal; condición y aumento. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_14.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 999,1000,1001. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 15
**Descuento electrodomésticos** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-15) · [Clase](Logica/Decena_02/Ejercicio_15.cs) · [Vista](Vistas/Decena_02/Ejercicio_15Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Compra` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: decimal; condición y descuento. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_15.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 2499,2500,2501. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 16
**Aumento salarial** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-16) · [Clase](Logica/Decena_02/Ejercicio_16.cs) · [Vista](Vistas/Decena_02/Ejercicio_16Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Sueldo` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: if/else; elegir porcentaje. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_16.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 999,1000. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 17
**Promedio parcial** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-17) · [Clase](Logica/Decena_02/Ejercicio_17.cs) · [Vista](Vistas/Decena_02/Ejercicio_17Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Calificación 1` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Calificación 2` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Label` con `Text=Calificación 3` y un `TextBox` con `(Name)=entrada3`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Promediar y comparar umbral. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_17.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 7,8,9. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 18
**Signo** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-18) · [Clase](Logica/Decena_02/Ejercicio_18.cs) · [Vista](Vistas/Decena_02/Ejercicio_18Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Número` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Tres ramas excluyentes. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_18.Resolver` y muestra el resultado en `salida`.
4. Pruebas: −1,0,1. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 19
**Mayor de tres** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-19) · [Clase](Logica/Decena_02/Ejercicio_19.cs) · [Vista](Vistas/Decena_02/Ejercicio_19Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Número 1` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Número 2` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Label` con `Text=Número 3` y un `TextBox` con `(Name)=entrada3`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Comparar tres valores; validar distintos. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_19.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 1,3,2. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 20
**Parejas iguales** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-20) · [Clase](Logica/Decena_02/Ejercicio_20.cs) · [Vista](Vistas/Decena_02/Ejercicio_20Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Número 1` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Número 2` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Label` con `Text=Número 3` y un `TextBox` con `(Name)=entrada3`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Evaluar las tres parejas con OR. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_20.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 1,2,3; 1,2,4. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 21
**Camisas** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-21) · [Clase](Logica/Decena_03/Ejercicio_21.cs) · [Vista](Vistas/Decena_03/Ejercicio_21Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Cantidad` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Precio unitario` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Calcular importe y seleccionar descuento. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_21.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 2 y 3 camisas. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 22
**Día semanal** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-22) · [Clase](Logica/Decena_03/Ejercicio_22.cs) · [Vista](Vistas/Decena_03/Ejercicio_22Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Día (1-7)` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: switch; validar rango. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_22.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 1,7,8. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 23
**Potencias** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-23) · [Clase](Logica/Decena_03/Ejercicio_23.cs) · [Vista](Vistas/Decena_03/Ejercicio_23Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=15 números (uno por línea)` y un `TextBox` con `(Name)=entrada1`. Configura `Multiline=True`, `ScrollBars=Vertical` y captura un valor por línea.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Recorrer entradas; calcular dos potencias por elemento. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_23.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 15 valores incluyendo 0 y −2. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 24
**Suma descendente** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-24) · [Clase](Logica/Decena_03/Ejercicio_24.cs) · [Vista](Vistas/Decena_03/Ejercicio_24Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - No agregues campos de entrada: los datos están definidos en el enunciado.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: for descendente y acumulador. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_24.Resolver` y muestra el resultado en `salida`.
4. Pruebas: Comprobar extremos. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 25
**Suma de pares** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-25) · [Clase](Logica/Decena_03/Ejercicio_25.cs) · [Vista](Vistas/Decena_03/Ejercicio_25Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - No agregues campos de entrada: los datos están definidos en el enunciado.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: for y acumulador. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_25.Resolver` y muestra el resultado en `salida`.
4. Pruebas: Comprobar 10 y 100. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 26
**Media de voltajes** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-26) · [Clase](Logica/Decena_03/Ejercicio_26.cs) · [Vista](Vistas/Decena_03/Ejercicio_26Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=20 voltajes (uno por línea)` y un `TextBox` con `(Name)=entrada1`. Configura `Multiline=True`, `ScrollBars=Vertical` y captura un valor por línea.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Validar cantidad; acumular y promediar. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_26.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 20 valores iguales. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 27
**Salario semanal** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-27) · [Clase](Logica/Decena_03/Ejercicio_27.cs) · [Vista](Vistas/Decena_03/Ejercicio_27Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Horas` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Separar horas normales y extras. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_27.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 39,40,41. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 28
**Horas dobles** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-28) · [Clase](Logica/Decena_03/Ejercicio_28.cs) · [Vista](Vistas/Decena_03/Ejercicio_28Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Horas` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Pago por hora` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Separar horas normales y excedentes. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_28.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 40,41. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 29
**Descuento artículo** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-29) · [Clase](Logica/Decena_03/Ejercicio_29.cs) · [Vista](Vistas/Decena_03/Ejercicio_29Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Precio` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Ramas por intervalos; consultar qué ocurre exactamente en 100. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_29.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 99,100,101,200. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 30
**Manzanas** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-30) · [Clase](Logica/Decena_03/Ejercicio_30.cs) · [Vista](Vistas/Decena_03/Ejercicio_30Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Kilos` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Precio por kilo` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Aplicar tabla; usar precisión de centésimas. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_30.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 2,2.01,5,5.01,10,10.01. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 31
**Viaje escolar** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-31) · [Clase](Logica/Decena_04/Ejercicio_31.cs) · [Vista](Vistas/Decena_04/Ejercicio_31Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Alumnos` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Seleccionar tarifa por intervalo. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_31.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 19,20,49,50,100,101. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 32
**Utilidades** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-32) · [Clase](Logica/Decena_04/Ejercicio_32.cs) · [Vista](Vistas/Decena_04/Ejercicio_32Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Salario mensual` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Antigüedad en años` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Seleccionar porcentaje por intervalo. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_32.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 0,1,2,5,10. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 33
**Categoría laboral** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-33) · [Clase](Logica/Decena_04/Ejercicio_33.cs) · [Vista](Vistas/Decena_04/Ejercicio_33Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Categoría (1-4)` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Sueldo` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: switch; aplicar porcentaje. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_33.Resolver` y muestra el resultado en `salida`.
4. Pruebas: Categorías 1 a 4 y 5. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 34
**Hospital** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-34) · [Clase](Logica/Decena_04/Ejercicio_34.cs) · [Vista](Vistas/Decena_04/Ejercicio_34Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Tipo (1-4)` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Días` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Seleccionar costo diario; calcular total. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_34.Resolver` y muestra el resultado en `salida`.
4. Pruebas: Cada tipo y 2 días. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 35
**Llamadas** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-35) · [Clase](Logica/Decena_04/Ejercicio_35.cs) · [Vista](Vistas/Decena_04/Ejercicio_35Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Clave de zona` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Minutos` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: switch con claves de tabla; calcular importe. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_35.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 12,29,clave inválida. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 36
**Operaciones numéricas** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-36) · [Clase](Logica/Decena_04/Ejercicio_36.cs) · [Vista](Vistas/Decena_04/Ejercicio_36Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Número 1` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Número 2` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Label` con `Text=Opción (1-4)` y un `TextBox` con `(Name)=entrada3`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: switch; controlar división por cero. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_36.Resolver` y muestra el resultado en `salida`.
4. Pruebas: Cada opción; divisor 0. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 37
**Calculadora** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-37) · [Clase](Logica/Decena_04/Ejercicio_37.cs) · [Vista](Vistas/Decena_04/Ejercicio_37Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Operación` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Número 1` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Label` con `Text=Número 2` y un `TextBox` con `(Name)=entrada3`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: switch de caracteres; controlar división por cero. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_37.Resolver` y muestra el resultado en `salida`.
4. Pruebas: S,r,P,m,d,x. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 38
**Jubilación** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-38) · [Clase](Logica/Decena_04/Ejercicio_38.cs) · [Vista](Vistas/Decena_04/Ejercicio_38Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Edad` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Antigüedad` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Condiciones combinadas; contemplar no elegible. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_38.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 59/24,60/24,59/25,60/25. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 39
**Medicina** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-39) · [Clase](Logica/Decena_04/Ejercicio_39.cs) · [Vista](Vistas/Decena_04/Ejercicio_39Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Tipo (0-3)` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Edad` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Elegir costo base y evaluar rango de edad. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_39.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 13,14,22,23. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 40
**Horas extras escalonadas** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-40) · [Clase](Logica/Decena_04/Ejercicio_40.cs) · [Vista](Vistas/Decena_04/Ejercicio_40Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Horas` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Separar reglas del enunciado; aclarar si se piden dos cálculos distintos. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_40.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 40,48,49. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 41
**Contar vocales** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-41) · [Clase](Logica/Decena_05/Ejercicio_41.cs) · [Vista](Vistas/Decena_05/Ejercicio_41Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=10 caracteres (uno por línea)` y un `TextBox` con `(Name)=entrada1`. Configura `Multiline=True`, `ScrollBars=Vertical` y captura un valor por línea.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Recorrer y contar vocales. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_41.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 10 vocales; ninguna. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 42
**Contar signos** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-42) · [Clase](Logica/Decena_05/Ejercicio_42.cs) · [Vista](Vistas/Decena_05/Ejercicio_42Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=20 números (uno por línea)` y un `TextBox` con `(Name)=entrada1`. Configura `Multiline=True`, `ScrollBars=Vertical` y captura un valor por línea.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Tres contadores y recorrido. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_42.Resolver` y muestra el resultado en `salida`.
4. Pruebas: Mezcla de signos y ceros. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 43
**Clasificar ventas** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-43) · [Clase](Logica/Decena_05/Ejercicio_43.cs) · [Vista](Vistas/Decena_05/Ejercicio_43Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=10 ventas (una por línea)` y un `TextBox` con `(Name)=entrada1`. Configura `Multiline=True`, `ScrollBars=Vertical` y captura un valor por línea.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Tres contadores por intervalo. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_43.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 100,101,299,300. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 44
**Serie armónica** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-44) · [Clase](Logica/Decena_05/Ejercicio_44.cs) · [Vista](Vistas/Decena_05/Ejercicio_44Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=N` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: for; acumulador decimal o double; evitar división entera. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_44.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 1,2,0. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 45
**Serie de potencias** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-45) · [Clase](Logica/Decena_05/Ejercicio_45.cs) · [Vista](Vistas/Decena_05/Ejercicio_45Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=N` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: for; potencia y acumulador; vigilar desbordamiento. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_45.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 1,2,3. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 46
**Tablas de multiplicar** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-46) · [Clase](Logica/Decena_05/Ejercicio_46.cs) · [Vista](Vistas/Decena_05/Ejercicio_46Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - No agregues campos de entrada: los datos están definidos en el enunciado.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Dos ciclos anidados; definir presentación de factores. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_46.Resolver` y muestra el resultado en `salida`.
4. Pruebas: Tablas 1 y 10. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 47
**Promedios de alumnos** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-47) · [Clase](Logica/Decena_05/Ejercicio_47.cs) · [Vista](Vistas/Decena_05/Ejercicio_47Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=60 calificaciones (una por línea)` y un `TextBox` con `(Name)=entrada1`. Configura `Multiline=True`, `ScrollBars=Vertical` y captura un valor por línea.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Dos ciclos; reiniciar acumulador por alumno. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_47.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 10 alumnos con notas constantes. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 48
**Retiro** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-48) · [Clase](Logica/Decena_05/Ejercicio_48.cs) · [Vista](Vistas/Decena_05/Ejercicio_48Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Nombre` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Edad` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Label` con `Text=Salario inicial` y un `TextBox` con `(Name)=entrada3`.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: do while; validar edad; definir periodicidad salarial y tratamiento de edad 65. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_48.Resolver` y muestra el resultado en `salida`.
4. Pruebas: Edad 64,65,inválida. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 49
**Complementaria** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-49) · [Clase](Logica/Decena_05/Ejercicio_49.cs) · [Vista](Vistas/Decena_05/Ejercicio_49Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=200 calificaciones (una por línea)` y un `TextBox` con `(Name)=entrada1`. Configura `Multiline=True`, `ScrollBars=Vertical` y captura un valor por línea.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Dos ciclos; solicitar criterio de derecho a complementaria antes de programar. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_49.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 40 alumnos; casos límite según criterio. Comprueba también entradas vacías o inválidas cuando aplique.

## Ejercicio 50
**Promedios de grupos** · [Enunciado original](.github/EJERCICIOS.md#ejercicio-50) · [Clase](Logica/Decena_05/Ejercicio_50.cs) · [Vista](Vistas/Decena_05/Ejercicio_50Form.cs)

1. Interfaz: construye los controles desde el diseñador.
   - Agrega un `Label` con `Text=Grupos` y un `TextBox` con `(Name)=entrada1`.
   - Agrega un `Label` con `Text=Alumnos por grupo` y un `TextBox` con `(Name)=entrada2`.
   - Agrega un `Label` con `Text=Materias por alumno` y un `TextBox` con `(Name)=entrada3`.
   - Agrega un `Label` con `Text=Calificaciones (una por línea)` y un `TextBox` con `(Name)=entrada4`. Configura `Multiline=True`, `ScrollBars=Vertical` y captura un valor por línea.
   - Agrega un `Button` con `(Name)=ejecutar`, `Text=Ejecutar`. Crea su evento `Click` haciendo doble clic.
   - Agrega un `TextBox` con `(Name)=salida`, `Multiline=True`, `ReadOnly=True` y `ScrollBars=Vertical` para mostrar los resultados.
2. Lógica: Ciclos anidados; acumular por materia, alumno y grupo; validar dimensiones. Define parámetros y retorno antes de escribir el cuerpo.
3. Evento: valida las entradas, llama a `Ejercicio_50.Resolver` y muestra el resultado en `salida`.
4. Pruebas: 1 grupo,1 alumno,1 materia; varios grupos. Comprueba también entradas vacías o inválidas cuando aplique.
