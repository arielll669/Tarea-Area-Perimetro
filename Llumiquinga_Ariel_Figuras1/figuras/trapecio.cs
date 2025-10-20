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
    public partial class trapecio : Form
    {
        private static trapecio instancia;
        private trapecio()
        {
            InitializeComponent();
        }
        public static trapecio ObtenerInstancia()
        {
            // Si la instancia es nula O si ya ha sido cerrada/eliminada
            if (instancia == null || instancia.IsDisposed)
            {
                instancia = new trapecio();
            }
            return instancia;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void btn_Click(object sender, EventArgs e)
        {
            try
            {
            decimal a = decimal.Parse(txt1.Text);
            decimal b = decimal.Parse(txt2.Text);
            decimal c = decimal.Parse(textBox3.Text);
            decimal d = decimal.Parse(txt4.Text);
                if (a < 0 || b < 0 || c < 0 ||d<0)
                {
                    MessageBox.Show("ingresa valores mayores a cero");
                    return;
                }
                if (txt1.Text==""||txt2.Text==""||textBox3.Text==""||txt4.Text=="")
                {
                    MessageBox.Show("Completa los campos con valores correctos");
                    return;
                }

            decimal area = c * b * a / 2;
            decimal p = a + b + 2 * (d);

            MessageBox.Show($"El área del trapecio es: {area:F2}\nEl perimetro del trapecio es: {p:F2}");

            }
            catch 
            {
                MessageBox.Show("ingresa los valores correctamente");
            }
        }
    }
}
