using System;
using System.Drawing;
using System.Windows.Forms;
namespace Fundamentos
{
    public partial class Main : Form
    {
        private FlowLayoutPanel menu;
        public Main()
        {
            InitializeComponent();
            Text = "Fundamentos de programación — 50 ejercicios";
            ClientSize = new Size(900, 650);
            Font = new Font("Arial", 10F);
            menu = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(12) };
            Controls.Add(menu);
            Agregar("01 · Mayor de 100", () => new Vistas.Decena_01.Ejercicio_01Form());
            Agregar("02 · Valor absoluto", () => new Vistas.Decena_01.Ejercicio_02Form());
            Agregar("03 · Mayor o menor", () => new Vistas.Decena_01.Ejercicio_03Form());
            Agregar("04 · Vocal", () => new Vistas.Decena_01.Ejercicio_04Form());
            Agregar("05 · Validar S", () => new Vistas.Decena_01.Ejercicio_05Form());
            Agregar("06 · Nombre diez veces", () => new Vistas.Decena_01.Ejercicio_06Form());
            Agregar("07 · Serie descendente", () => new Vistas.Decena_01.Ejercicio_07Form());
            Agregar("08 · Serie negativa", () => new Vistas.Decena_01.Ejercicio_08Form());
            Agregar("09 · Serie ascendente negativa", () => new Vistas.Decena_01.Ejercicio_09Form());
            Agregar("10 · Múltiplos de cinco", () => new Vistas.Decena_01.Ejercicio_10Form());
            Agregar("11 · Pares hasta N", () => new Vistas.Decena_02.Ejercicio_11Form());
            Agregar("12 · Orden ascendente", () => new Vistas.Decena_02.Ejercicio_12Form());
            Agregar("13 · Suma o resta", () => new Vistas.Decena_02.Ejercicio_13Form());
            Agregar("14 · Aumento 45%", () => new Vistas.Decena_02.Ejercicio_14Form());
            Agregar("15 · Descuento electrodomésticos", () => new Vistas.Decena_02.Ejercicio_15Form());
            Agregar("16 · Aumento salarial", () => new Vistas.Decena_02.Ejercicio_16Form());
            Agregar("17 · Promedio parcial", () => new Vistas.Decena_02.Ejercicio_17Form());
            Agregar("18 · Signo", () => new Vistas.Decena_02.Ejercicio_18Form());
            Agregar("19 · Mayor de tres", () => new Vistas.Decena_02.Ejercicio_19Form());
            Agregar("20 · Parejas iguales", () => new Vistas.Decena_02.Ejercicio_20Form());
            Agregar("21 · Camisas", () => new Vistas.Decena_03.Ejercicio_21Form());
            Agregar("22 · Día semanal", () => new Vistas.Decena_03.Ejercicio_22Form());
            Agregar("23 · Potencias", () => new Vistas.Decena_03.Ejercicio_23Form());
            Agregar("24 · Suma descendente", () => new Vistas.Decena_03.Ejercicio_24Form());
            Agregar("25 · Suma de pares", () => new Vistas.Decena_03.Ejercicio_25Form());
            Agregar("26 · Media de voltajes", () => new Vistas.Decena_03.Ejercicio_26Form());
            Agregar("27 · Salario semanal", () => new Vistas.Decena_03.Ejercicio_27Form());
            Agregar("28 · Horas dobles", () => new Vistas.Decena_03.Ejercicio_28Form());
            Agregar("29 · Descuento artículo", () => new Vistas.Decena_03.Ejercicio_29Form());
            Agregar("30 · Manzanas", () => new Vistas.Decena_03.Ejercicio_30Form());
            Agregar("31 · Viaje escolar", () => new Vistas.Decena_04.Ejercicio_31Form());
            Agregar("32 · Utilidades", () => new Vistas.Decena_04.Ejercicio_32Form());
            Agregar("33 · Categoría laboral", () => new Vistas.Decena_04.Ejercicio_33Form());
            Agregar("34 · Hospital", () => new Vistas.Decena_04.Ejercicio_34Form());
            Agregar("35 · Llamadas", () => new Vistas.Decena_04.Ejercicio_35Form());
            Agregar("36 · Operaciones numéricas", () => new Vistas.Decena_04.Ejercicio_36Form());
            Agregar("37 · Calculadora", () => new Vistas.Decena_04.Ejercicio_37Form());
            Agregar("38 · Jubilación", () => new Vistas.Decena_04.Ejercicio_38Form());
            Agregar("39 · Medicina", () => new Vistas.Decena_04.Ejercicio_39Form());
            Agregar("40 · Horas extras escalonadas", () => new Vistas.Decena_04.Ejercicio_40Form());
            Agregar("41 · Contar vocales", () => new Vistas.Decena_05.Ejercicio_41Form());
            Agregar("42 · Contar signos", () => new Vistas.Decena_05.Ejercicio_42Form());
            Agregar("43 · Clasificar ventas", () => new Vistas.Decena_05.Ejercicio_43Form());
            Agregar("44 · Serie armónica", () => new Vistas.Decena_05.Ejercicio_44Form());
            Agregar("45 · Serie de potencias", () => new Vistas.Decena_05.Ejercicio_45Form());
            Agregar("46 · Tablas de multiplicar", () => new Vistas.Decena_05.Ejercicio_46Form());
            Agregar("47 · Promedios de alumnos", () => new Vistas.Decena_05.Ejercicio_47Form());
            Agregar("48 · Retiro", () => new Vistas.Decena_05.Ejercicio_48Form());
            Agregar("49 · Complementaria", () => new Vistas.Decena_05.Ejercicio_49Form());
            Agregar("50 · Promedios de grupos", () => new Vistas.Decena_05.Ejercicio_50Form());
        }
        private void Agregar(string titulo, Func<Form> crear)
        {
            var boton = new Button { Text = titulo, Width = 270, Height = 48, Margin = new Padding(5) };
            boton.Click += (s, e) => { using (var vista = crear()) vista.ShowDialog(this); };
            menu.Controls.Add(boton);
        }
    }
}
