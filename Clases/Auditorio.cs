using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Grupal.Clases
{
    public class Auditorio : Sala
    {
        public bool tieneEquipoDeSonido { get; set; }

        public override Reserva Reservar(Evento evento)
        {
            string estado = evento.cantidadDeAsistentes >= 30
                ? "Confirmada"
                : "Rechazada";

            return new Reserva { Sala = this, Evento = evento, Estado = estado };
        }

    }
}

