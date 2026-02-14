using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Graficador2D
{
    public partial class Integrantes_e_Instrucciones : Form
    {
        public Integrantes_e_Instrucciones()
        {
            InitializeComponent();
        }

        private void btnIrGraficador_Click(object sender, EventArgs e)
        {
            Form1 graficador = new Form1();
            graficador.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
