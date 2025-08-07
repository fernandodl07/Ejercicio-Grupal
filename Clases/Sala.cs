using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Grupal.Clases
{
        public abstract class Sala
        {
            public string nombre { get; set; }
            public int capacidad { get; set; }
            public string ubicacion { get; set; }

            public abstract Reserva Reservar(Evento evento);
        }


}
