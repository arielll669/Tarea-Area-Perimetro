using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace figuras
{
    public partial class rectangulo : Form
    {
        private static rectangulo instancia;
        private rectangulo()
        {
            InitializeComponent();
        }

        // 3. Método ESTÁTICO y PÚBLICO para obtener la instancia
        // La palabra 'public' es crucial para que 'Home' pueda llamarlo.
        public static rectangulo ObtenerInstancia()
        {
            // Si la instancia es nula O si ya ha sido cerrada/eliminada
            if (instancia == null || instancia.IsDisposed)
            {
                instancia = new rectangulo();
            }
            return instancia;
        }

        private void btn_Click(object sender, EventArgs e)
        {
            try
            {
                decimal a = decimal.Parse(txt1.Text);
                decimal b = decimal.Parse(txt2.Text);

                if (a < 0 || b < 0)
                {
                    MessageBox.Show("ingresa valores mayores a cero");
                    return;
                }
                if (txt1.Text == "" || txt2.Text == "")
                {
                    MessageBox.Show("Completa los campos con valores correctos");
                    return;
                }

                decimal area = a * b;
                decimal per = 2 * (a) + 2 * (b);

                MessageBox.Show("el area de tu rectangulo es: " + area + "\nel perimetro de tu rectangulo es: " + per);
            }
            catch {
                MessageBox.Show("ingresa los valores correctamente");
            }
        }
    }
}
