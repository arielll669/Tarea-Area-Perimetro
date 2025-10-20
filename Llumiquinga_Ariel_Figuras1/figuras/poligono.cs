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
    public partial class poligono : Form
    {
        private static poligono instancia;
        private poligono()
        {
            InitializeComponent();
        }
        public static poligono ObtenerInstancia()
        {
            // Si la instancia es nula O si ya ha sido cerrada/eliminada
            if (instancia == null || instancia.IsDisposed)
            {
                instancia = new poligono();
            }
            return instancia;
        }

        private void btn_Click(object sender, EventArgs e)
        {
            try
            {
                double a = double.Parse(txt1.Text);
                double b = double.Parse(txt2.Text);

                if (txt1.Text == "" || txt2.Text == "")
                {
                    MessageBox.Show("Ingresa valores");
                    return;
                }
                if (a < 0 || b < 0)
                {
                    MessageBox.Show("Ingresa valores mayores a cero.");
                    return;
                }
                double p = 5 * a;
                double area = p * b / 2;
                MessageBox.Show($"El área del poligono es: {area:F2}\nEl perimetro del poligono es: {p:F2}");
                //usar $ para interpolar cadenas o sea poner los valores de las variables en la cadena de string
            }
            catch
            {
                MessageBox.Show("Ingresa tus valores correctamente");
            }
        }
    }
}
