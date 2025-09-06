using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Actividad04_C
{
    public partial class Actividad04Formulario : Form
    {
        public Actividad04Formulario()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tbApellido.Clear();
            tbNombre.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string Apellidos = tbApellido.Text;
            string Nombre = tbNombre.Text;
            string Tel = tbTelefono.Text;
            string Edad = tbEdad.Text;
            string Estatura = tbEstatura.Text;
            string Genero = "";
            if (rbFemenino.Checked)
            {
                Genero = "Femenino";

            }
            else if (rbMasculino.Checked)
            {
                Genero = "Masculino";
            }
            string datos = $"´Nombre: {Nombre}\r\n Apellidos: {Apellidos}\n\r" +
                $"Telefono: {Tel}\n\r Edad: {Edad}\n\r" +
                $"Estatura: {Estatura}\n\r Genero: {Genero}\n\r ";
          
            string ruta = "C:\\Users\\Lidia\\Downloads\\30LIDTSPROGRAMAS.txt";
            bool archivoExiste = File.Exists(ruta);
            using (StreamWriter writer = new StreamWriter(ruta,true))
            {
                if(archivoExiste)
                {
                    writer.WriteLine();
                }
                writer.WriteLine(datos);
            }
            MessageBox.Show(datos, "Valores ingresados",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
