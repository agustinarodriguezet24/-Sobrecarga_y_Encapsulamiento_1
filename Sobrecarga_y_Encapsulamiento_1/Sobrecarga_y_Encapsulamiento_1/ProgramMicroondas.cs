using System;

namespace SimuladorMicroondas
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Ingrese potencia (1 a 10): ");
            int potencia = Convert.ToInt32(Console.ReadLine());

            Microondas micro = new Microondas(potencia);

            int opcion = -1;


            while (opcion != 0)
            {

                Console.Clear();

                Console.WriteLine("===== MICROONDAS =====");

                if (micro.PuertaAbierta)
                {
                    Console.WriteLine("Puerta: ABIERTA");
                }

                else
                {
                    Console.WriteLine("Puerta: CERRADA");
                }

                if (micro.EnFuncionamiento)
                {
                    Console.WriteLine("Estado: FUNCIONANDO");
                }

                else
                {
                    Console.WriteLine("Estado: DETENIDO");
                }


                Console.WriteLine("Potencia: " + micro.Potencia);
                Console.WriteLine("Tiempo: " + micro.PANTALLA_TIEMPO);

                Console.WriteLine();
                Console.WriteLine("1 - Abrir/Cerrar puerta");
                Console.WriteLine("2 - Agregar 30 segundos");
                Console.WriteLine("3 - Agregar tiempo exacto");
                Console.WriteLine("4 - Iniciar");
                Console.WriteLine("5 - Detener");
                Console.WriteLine("0 - Salir");

                Console.Write("Opcion: ");
                opcion = Convert.ToInt32(Console.ReadLine());


                switch (opcion)
                {

                    case 1:
                        micro.AbrirCerrarPuerta();
                        break;

                    case 2:
                        micro.AgregarTiempo();
                        break;

                    case 3:
                        Console.Write("Ingrese segundos: ");
                        int segundos = Convert.ToInt32(Console.ReadLine());

                        micro.AgregarTiempo(segundos);
                        break;

                    case 4:
                        micro.Iniciar();
                        break;

                    case 5:
                        micro.Detener();
                        break;
                }

            }
        }
    }
}