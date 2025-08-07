using Ejercicio_Grupal.Clases;

internal class Program
{
    private static void Main(string[] args)
    {
        List<Sala> salas = new List<Sala>
        {
            new SalaComun { nombre = "Sala Cristal", capacidad = 20, ubicacion = "Torre 1", tieneProyector = true },
            new Auditorio { nombre = "Auditorio Central", capacidad = 100, ubicacion = "Torre 2", tieneEquipoDeSonido = true },
            new Laboratorio { nombre = "Laboratorio Computación", capacidad = 40, ubicacion = "Torre 3", computadoras = 40 }
        };

        List<Evento> eventos = new List<Evento>
        {
            new Evento("Clase", 15, "Bryan Lopez", "Clase de inglés básico"),
            new Evento("Conferencia", 40, "Lourdes Rodriguez", "Charla sobre IA"),
            new Evento("Práctica", 10, "Juan Lopez", "Laboratorio de redes")
        };

        List<Reserva> reservasRealizadas = new List<Reserva>();

        foreach (var evento in eventos)
        {
            Console.WriteLine($"\n--- Reservas para evento: {evento.tipo} ---");
            foreach (var sala in salas)
            {
                Reserva reserva = sala.Reservar(evento);
                reserva.Mostrar();
                reservasRealizadas.Add(reserva);
            }
        }

        Console.WriteLine("\n=== RESUMEN FINAL DE RESERVAS ===");
        foreach (var r in reservasRealizadas)
        {
            r.Mostrar();
        }

    }
}