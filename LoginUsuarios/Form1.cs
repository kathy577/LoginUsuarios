using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace LoginUsuarios
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtPass_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            StreamWriter escribir = new StreamWriter("usuarios.txt", true);
            escribir.WriteLine("Usuario:" + txtUsuario.Text + "  " + "Alias:" + txtAlias.Text + "  " + "Pass:" + txtPass.Text );

            txtUsuario.Clear();
            txtRepetir.Clear();
            txtPass.Clear();
            txtAlias.Clear();

            escribir.Close();
            escribir.Dispose();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
