using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Globalization;

namespace Graficador2D
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            chart1.Series.Clear();

            Series serie = new Series("Funcion");
            serie.ChartType = SeriesChartType.Spline;
            serie.BorderWidth = 3;

            chart1.Series.Add(serie);

            chart1.ChartAreas[0].AxisX.Minimum = -5;
            chart1.ChartAreas[0].AxisX.Maximum = 5;

            chart1.ChartAreas[0].AxisY.Minimum = -10;
            chart1.ChartAreas[0].AxisY.Maximum = 10;

            chart1.ChartAreas[0].AxisX.Crossing = 0;
            chart1.ChartAreas[0].AxisY.Crossing = 0;
        }

        private double EvaluarFuncion(string funcion, double x) 
        {
            switch (funcion.ToLower()) 
            {
                case "x^2":
                    return Math.Pow(x, 2);  

                case "sin(x)":
                    return Math.Sin(x);

                case "cos(x)":
                    return Math.Cos(x);

                case "tan(x)":
                    double y = Math.Tan(x);

                    if (Math.Abs(y) > 20)   // límite visual
                        return double.NaN;
                    return y;

                case "sin^-1(x)":
                    if (x < -1 || x > 1)
                        return double.NaN;
                    return Math.Asin(x);

                case "cos^-1(x)":
                    if (x < -1 || x > 1)
                        return double.NaN;
                    return Math.Acos(x);

                case "atan(x)":
                case "tan^-1(x)":
                    return Math.Atan(x);

                case "ln(x)":
                    if (x <= 0)
                        return double.NaN;
                    return Math.Log(x);

                case "log(x)":
                    if (x <= 0)
                        return double.NaN;
                    return Math.Log10(x);

                case "sqrt(x)":
                    if (x < 0)
                        return double.NaN;
                    return Math.Sqrt(x);

                case "x^3":
                    return Math.Pow(x, 3);

                default:
                    if (double.TryParse(funcion, NumberStyles.Any, CultureInfo.InvariantCulture, out double constance))
                        return constance;
                    throw new Exception("Funcion ingresada no reconocida. Use: use las funciones recomendadas o ingrese un numero");
            }
        }

        private void grpIndicaciones_Enter(object sender, EventArgs e)
        {

        }

        private void btnGraficar_Click(object sender, EventArgs e)
        {
            chart1.Series["Funcion"].Points.Clear(); 
            string funcion = txtFuncion.Text.Trim().ToLower();
            try
            {
                bool haypuntos = false;
                for (double x = -5; x <= 5; x += 0.1)
                {
                    double y = EvaluarFuncion(funcion, x);
                    chart1.Series["Funcion"].Points.AddXY(x, y);
                    haypuntos = true;
                }
                if (!haypuntos)
                {
                    MessageBox.Show("La funcion no puede ser graficada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Error: " + ex.Message, "Funcion invalida", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            chart1.Series["Funcion"].Points.Clear();
            txtFuncion.Clear();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Integrantes_e_Instrucciones instrucciones = new Integrantes_e_Instrucciones();
            instrucciones.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }

}
