using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListasObjetos
{
    internal class Trabajador: Persona
    {
        public Trabajador() { }
        public Trabajador(string nombre, string profesion, string experiencia, string habilidades, string contactos, string empresa) 
            : base(nombre, profesion, experiencia, habilidades, contactos)
        {
            Empresa = empresa;
        }
        public string Empresa { get; set; }


    }
}
