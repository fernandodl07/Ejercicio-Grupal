using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Grupal.Clases
{
    public class Evento
    {
        public string tipo { get; set; }
        public int cantidadDeAsistentes { get; set; }
        public string organizador { get; private set; }
        private string notasPrivadas;

        public Evento(string tipo, int asistentes, string organizador, string notas)
        {
            this.tipo = tipo;
            this.cantidadDeAsistentes = asistentes;
            this.organizador = organizador;
            this.notasPrivadas = notas;
        }

        public string VerNotas() => notasPrivadas;

    }
}
