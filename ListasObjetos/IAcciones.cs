using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListasObjetos
{
    internal interface IAcciones
    {
        List<Trabajador> MostrarTrabajador();

        bool AgregarTrabajador(string nombre, string profesion, string experiencia, string habilidades, string contactos, string empresa);

        bool eliminarTrabajador(string Nombre);

        bool ActualizarTrabajador(string nombre, string profesion, string experiencia, string habilidades, string contactos, string empresa);

        bool ExportarExcel();
    }
}
