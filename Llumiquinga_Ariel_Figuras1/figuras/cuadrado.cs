using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace figuras
{
    public partial class cuadrado : Form
    {
        private static cuadrado instancia;
        private cuadrado()
        {
            InitializeComponent();
        }

        public static cuadrado ObtenerInstancia()
        {
            // Si la instancia es nula O si ya ha sido cerrada/eliminada
            if (instancia == null || instancia.IsDisposed)
            {
                instancia = new cuadrado();
            }
            return instancia;
        }

        private void rectanguloToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void btn_Click(object sender, EventArgs e)
        {
            try
            {
                double a = double.Parse(txt1.Text);
                if (a < 0)
                {
                    MessageBox.Show("Ingresa un valor positivo");
                    return;
                }
                if (txt1.Text == "")
                {
                    MessageBox.Show("ingresa el valor");
                    return;
                }

                double area = a*a;
                double perimetro = 4*a;
                MessageBox.Show("El área de tu cuadrado es: " + area + "\nEl perimetro de tu cuadrado es: "+perimetro);
            }
            catch 
            {
                MessageBox.Show("ingresa los valores correctamente");
            }
        }
    }
}
