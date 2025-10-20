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
    public partial class rombo : Form
    {
        private static rombo instancia;
        private rombo()
        {
            InitializeComponent();
        }


        public static rombo ObtenerInstancia()
        {
            // Si la instancia es nula O si ya ha sido cerrada/eliminada
            if (instancia == null || instancia.IsDisposed)
            {
                instancia = new rombo();
            }
            return instancia;
        }

        private void btn_Click(object sender, EventArgs e)
        {
            try
            {

                decimal a = decimal.Parse(txt1.Text);
                decimal b = decimal.Parse(txt2.Text);
                decimal c = decimal.Parse(txt3.Text);

                if (a < 0 || b < 0||c<0)
                {
                    MessageBox.Show("ingresa valores mayores a cero");
                    return;
                }
                if (txt1.Text==""||txt2.Text==""||txt3.Text=="")
                {
                    MessageBox.Show("Completa los campos con valores correctos");
                    return;
                }

                decimal area = a * b;
                decimal per = 4 * (c);

                MessageBox.Show("el area de tu rombo es: " + area + "\nel perimetro de tu rombo es: " + per);
            }
            catch 
            {
                MessageBox.Show("ingresa los valores correctamente");
            }
        }
    }
}
