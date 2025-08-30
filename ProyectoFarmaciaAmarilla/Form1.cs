using ProyectoFarmaciaAmarilla.View;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoFarmaciaAmarilla
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCRUD_Click(object sender, EventArgs e)
        {
            //realizamos una instancia del formulario de la segunda ventana
            FormularioCRUD ventana2 = new FormularioCRUD();
            //mostramos la segunda ventana con .Show();
            ventana2.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
