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
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        // Método de ayuda para simplificar el código
        private void ShowSingletonForm(Form form)
        {
            if (form.WindowState == FormWindowState.Minimized)
            {
                form.WindowState = FormWindowState.Normal;
            }
            form.Show();
            form.BringToFront();
        }

        private void rectanguloToolStripMenuItem_Click(object sender, EventArgs e)
        {


        }

        private void cuadradoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // LLamada al Singleton
            cuadrado form1 = cuadrado.ObtenerInstancia();
            // Nota: Si usas MDI, podrías agregar: form1.MdiParent = this;
            ShowSingletonForm(form1);
        }

        private void rectanguloToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            rectangulo form2 = rectangulo.ObtenerInstancia();
            ShowSingletonForm(form2);
        }

        private void trianguloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            triangulo form3 = triangulo.ObtenerInstancia();
            ShowSingletonForm(form3);
        }

        private void romboToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rombo form4 = rombo.ObtenerInstancia();
            ShowSingletonForm(form4);
        }

        private void romboideToolStripMenuItem_Click(object sender, EventArgs e)
        {
            romboide form5 = romboide.ObtenerInstancia();
            ShowSingletonForm(form5);
        }

        private void trapecioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            trapecio form6 = trapecio.ObtenerInstancia();
            ShowSingletonForm(form6);
        }

        private void circuloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            circulo form7 = circulo.ObtenerInstancia();
            ShowSingletonForm(form7);
        }

        private void pentagonoToolStripMenuItem_Click(object sender, EventArgs e)
        {

            poligono form8 = poligono.ObtenerInstancia();
            ShowSingletonForm(form8);
        }

        private void figurasToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
