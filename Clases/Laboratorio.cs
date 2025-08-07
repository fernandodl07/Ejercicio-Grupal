using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Grupal.Clases
{
    public class Laboratorio : Sala
    {
        public int computadoras { get; set; }

        public override Reserva Reservar(Evento evento)
        {
            string estado = evento.cantidadDeAsistentes <= computadoras
                ? "Confirmada"
                : "Rechazada";

            return new Reserva { Sala = this, Evento = evento, Estado = estado };
        }

    }
}
