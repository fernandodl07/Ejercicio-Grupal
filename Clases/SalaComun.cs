using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Grupal.Clases
{
    public class SalaComun : Sala
    {
        public bool tieneProyector { get; set; }

        public override Reserva Reservar(Evento evento)
        {
            string estado = evento.cantidadDeAsistentes <= capacidad
                ? "Confirmada"
                : "Rechazada";

            return new Reserva { Sala = this, Evento = evento, Estado = estado };
        }


    }
}
