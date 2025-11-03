using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diccionario_de_Winforms
{
    public partial class Form1 : Form
    {
        Acciones acciones = new Acciones();
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (acciones AgregarAlumno(Convert.ToInt32(TextbID.Text),TextbNombre.Text,Convert.ToInt32(TextbMatricula.Text)))
            {
                MessageBox.Show("Agregado con exito");
            }
            else
            {
                MessageBox.Show("Error al agregar");
            }
        }
    }
}
