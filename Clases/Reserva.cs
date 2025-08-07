using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Grupal.Clases
{
    public class Reserva
    {

        public Sala Sala { get; set; }
        public Evento Evento { get; set; }
        public string Estado { get; set; }

        public void Mostrar()
        {
            Console.WriteLine($"Sala: {Sala.nombre} - Evento: {Evento.tipo} - Estado: {Estado}");
        }


    }
}