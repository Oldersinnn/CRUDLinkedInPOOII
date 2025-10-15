using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListasObjetos
{
    internal class Persona
    {
        public Persona() { }

        public Persona(string nombre, string profesion, string experiencia, string habilidades, string contactos)
        {
            Nombre = nombre;
            Profesion = profesion;
            Experiencia = experiencia;
            Habilidades = habilidades;
            Contactos = contactos;
        }

        public string Nombre { get; set; }
        public string Profesion { get; set; }
        public string Experiencia { get; set; }
        public string Habilidades { get; set; }
        public string Contactos { get; set; }
    }
}
