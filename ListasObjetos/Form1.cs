using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListasObjetos
{
    public partial class Form1 : Form
    {
        Acciones acc= new Acciones();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgbTrabajadores.ReadOnly = true;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if(acc.AgregarAlumno(txbNombre.Text, txbProfesion.Text, txbExperiencia.Text, txbHabilidades.Text, txbContactos.Text, txbEmpresa.Text))
                {

                MessageBox.Show("Trabajador agregado");

                dgbTrabajadores.DataSource = null;
                dgbTrabajadores.DataSource = acc.MostrarAlumno();
                txbNombre.Text = "";
                txbProfesion.Text = "";
                txbExperiencia.Text = "";
                txbContactos.Text = "";
                txbEmpresa.Text = "";
                txbHabilidades.Text = "";

            }
            else
            {
                MessageBox.Show("Error al agregar trabajador");
            }

        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            dgbTrabajadores.DataSource = null;
            dgbTrabajadores.DataSource = acc.MostrarAlumno();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string nombre = Convert.ToString(dgbTrabajadores.CurrentRow.Cells["Nombre"].Value);
            acc.eliminarAlumno(nombre);
            dgbTrabajadores.DataSource = null;
            dgbTrabajadores.DataSource = acc.MostrarAlumno();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            string nombre = txbNombre.Text;
            string profesion = txbProfesion.Text;
            string experiencia = txbExperiencia.Text;
            string contactos = txbContactos.Text;
            string empresa = txbEmpresa.Text;
            string habilidades = txbHabilidades.Text;


            acc.ActualizarAlumno(nombre, profesion, experiencia, contactos, empresa, habilidades);
            dgbTrabajadores.DataSource = null;
            dgbTrabajadores.DataSource = acc.MostrarAlumno();
        }

        private void dgbAlumnos_SelectionChanged(object sender, EventArgs e)
        {
            string nombre = Convert.ToString(dgbTrabajadores.CurrentRow.Cells["Nombre"].Value);
            string profesion = Convert.ToString(dgbTrabajadores.CurrentRow.Cells["Profesion"].Value);
            string experiencia = Convert.ToString(dgbTrabajadores.CurrentRow.Cells["Experiencia"].Value);
            string contactos = Convert.ToString(dgbTrabajadores.CurrentRow.Cells["Contactos"].Value);
            string empresa = Convert.ToString(dgbTrabajadores.CurrentRow.Cells["Empresa"].Value);
            string habilidades = Convert.ToString(dgbTrabajadores.CurrentRow.Cells["Habilidades"].Value);

            txbNombre.Text = nombre;
            txbProfesion.Text = profesion;
            txbExperiencia.Text = experiencia;
            txbContactos.Text = contactos;
            txbEmpresa.Text = empresa;
            txbHabilidades.Text = habilidades;
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            acc.ExportarExcel();
        }
    }
}
