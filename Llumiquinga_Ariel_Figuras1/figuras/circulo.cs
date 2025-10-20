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
    public partial class circulo : Form
    {
        private static circulo instancia;
        private circulo()
        {
            InitializeComponent();
        }
        public static circulo ObtenerInstancia()
        {
            // Si la instancia es nula O si ya ha sido cerrada/eliminada
            if (instancia == null || instancia.IsDisposed)
            {
                instancia = new circulo();
            }
            return instancia;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btn_Click(object sender, EventArgs e)
        {
            try
            {
                double d = double.Parse(txt1.Text);
                double r = double.Parse(txt2.Text);

                if (d < 0 || r < 0)
                {
                    MessageBox.Show("Ingresa valores mayores a cero");
                    return;
                }
                if (txt1.Text == "" || txt2.Text == "")
                {
                    MessageBox.Show("Ingresa valores");
                    return;
                }
                double p = Math.PI * d;
                double area = Math.PI * Math.Pow(r, 2);
                MessageBox.Show($"El área del circulo es: {area:F2}\nEl perimetro del circulo es: {p:F2}");
                //usar $ para interpolar cadenas o sea poner los valores de las variables en la cadena de string

            }
            catch 
            {
                MessageBox.Show("Completa los campos correctamente");
            }
        }
    }
}
