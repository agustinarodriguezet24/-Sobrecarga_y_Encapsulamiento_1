using System;

namespace SimuladorInvernadero
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Ingrese nombre del sector: ");
            string sector = Console.ReadLine();

            Console.Write("Ingrese tipo de cultivo (TROPICAL o DESERTICO): ");
            string cultivo = Console.ReadLine();

            Invernadero inv = new Invernadero(sector, cultivo);

            int opcion = -1;


            while (opcion != 0)
            {
                Console.Clear();

                Console.WriteLine("===== INVERNADERO =====");

                Console.WriteLine(inv.REPORTE_ESTADO);

                Console.WriteLine("Temperatura: " + inv.TemperaturaActual + "°");

                Console.WriteLine("Humedad: " + inv.HumedadSuelo + "%");

                if (inv.SistemaRiegoActivo)
                {
                    Console.WriteLine("Riego: ACTIVO");
                }

                else
                {
                    Console.WriteLine("Riego: INACTIVO");
                }

                if (inv.CalefaccionActiva)
                {
                    Console.WriteLine("Calefaccion: ACTIVA");
                }

                else
                {
                    Console.WriteLine("Calefaccion: INACTIVA");
                }

                Console.WriteLine();
                Console.WriteLine("1 - Simular paso del tiempo");
                Console.WriteLine("2 - Forzar clima");
                Console.WriteLine("3 - Ejecutar control automatico");
                Console.WriteLine("0 - Salir");


                Console.Write("Opcion: ");
                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        inv.SimularClima();
                        break;

                    case 2:
                        Console.Write("Ingrese humedad: ");
                        int humedad = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Ingrese temperatura: ");
                        int temperatura = Convert.ToInt32(Console.ReadLine());

                        inv.SimularClima(humedad, temperatura);
                        break;

                    case 3:
                        inv.ControlAutomatico();
                        break;

                }
            }
        }
    }
}