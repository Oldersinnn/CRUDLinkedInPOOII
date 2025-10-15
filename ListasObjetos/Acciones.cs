using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ListasObjetos
{
    internal class AlumnoEventArgs : EventArgs
    {
        public Trabajador Trabajador { get; }
        public string Nombre => Trabajador?.Nombre ?? "";
        public AlumnoEventArgs(Trabajador alumno) => Trabajador = Trabajador;
    }

    internal class Acciones : IAcciones
    {
        List<Trabajador> trabajador = new List<Trabajador>();
        Trabajador a = new Trabajador();
        public bool AgregarTrabajador(string nombre, string profesion, string experiencia, string habilidades, string contactos, string empresa)
        {
            try
            {
                trabajador.Add(new Trabajador(nombre, profesion, experiencia, habilidades, contactos, empresa));
                return true;

            }
            catch (Exception)
            {

                throw;
            }

        }

        public List<Trabajador> MostrarTrabajador()
        {
            return trabajador;
        }

        public bool ActualizarTrabajador(string nombre, string profesion, string experiencia, string habilidades, string contactos, string empresa)
        {
            try
            {
                var t = trabajador.FirstOrDefault(x => x.Nombre == nombre);
                if (t == null)
                    return false;

                t.Nombre = nombre;
                t.Profesion = profesion;
                t.Experiencia = experiencia;
                t.Habilidades = habilidades;
                t.Contactos = contactos;
                t.Empresa = empresa;

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool eliminarTrabajador(string nombre)
        {
            try
            {
                var t = trabajador.FirstOrDefault(x => x.Nombre == nombre);
                if (t == null)
                    return false;

                return trabajador.Remove(t);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool ExportarExcel()
        {
            using (var workbook = new XLWorkbook())
            {

                var worksheet = workbook.Worksheets.Add("Trabajadores");
                string ruta = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\Trabajadores.xlsx";
                // Encabezados
                worksheet.Cell(1, 1).Value = "Nombre";
                worksheet.Cell(1, 2).Value = "Profesion";
                worksheet.Cell(1, 3).Value = "Experiencia";
                worksheet.Cell(1, 4).Value = "Contactos";
                worksheet.Cell(1, 5).Value = "Empresa";
                worksheet.Cell(1, 6).Value = "Habilidades";


                // Datos
                for (int i = 0; i < trabajador.Count; i++)
                {
                    worksheet.Cell(i + 2, 1).Value = trabajador[i].Nombre;
                    worksheet.Cell(i + 2, 2).Value = trabajador[i].Profesion;
                    worksheet.Cell(i + 2, 3).Value = trabajador[i].Experiencia;
                    worksheet.Cell(i + 2, 4).Value = trabajador[i].Contactos;
                    worksheet.Cell(i + 2, 5).Value = trabajador[i].Empresa;
                    worksheet.Cell(i + 2, 6).Value = trabajador[i].Habilidades;
                }

                workbook.SaveAs(ruta);
                return true;
            }
        }
    }
}
