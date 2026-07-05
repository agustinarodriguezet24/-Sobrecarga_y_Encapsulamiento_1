using System;

namespace SimuladorSmartTV
{

    class Program
    {

        static void Main(string[] args)
        {

            Console.Write("Ingrese marca: ");
            string marca = Console.ReadLine();

            Console.Write("Ingrese pulgadas: ");
            int pulgadas = Convert.ToInt32(Console.ReadLine());

            Console.Write("Es premium? (s/n): ");
            string respuesta = Console.ReadLine();

            bool premium = respuesta.ToLower() == "s";

            SmartTV tv = new SmartTV(marca, pulgadas, premium);

            int opcion = -1;


            while (opcion != 0)
            {

                Console.Clear();

                Console.WriteLine("===== SMART TV =====");
                Console.WriteLine("CONFIG: " + tv.CODIGO_CONFIG);

                if (tv.Encendido)
                {
                    Console.WriteLine("Estado: ON");

                }

                else
                {
                    Console.WriteLine("Estado: OFF");

                }

                Console.WriteLine("Canal: " + tv.CanalActual);


                if (tv.Volumen == 0)
                {
                    Console.WriteLine("Volumen: MUTE");
                }
                else
                {
                    Console.WriteLine("Volumen: " + tv.Volumen);
                }


                Console.WriteLine();
                Console.WriteLine("1 - Power");
                Console.WriteLine("2 - Canal +");
                Console.WriteLine("3 - Ir a canal");
                Console.WriteLine("4 - Volumen +");
                Console.WriteLine("5 - Volumen -");
                Console.WriteLine("0 - Salir");

                Console.Write("Opcion: ");
                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {

                    case 1:
                        tv.Power();
                        break;

                    case 2:
                        tv.CambiarCanal();
                        break;

                    case 3:
                        Console.Write("Ingrese canal: ");
                        int canal = Convert.ToInt32(Console.ReadLine());

                        tv.CambiarCanal(canal);
                        break;

                    case 4:
                        tv.RegularVolumen(true);
                        break;

                    case 5:
                        tv.RegularVolumen(false);
                        break;

                }

            }
        }
    }
}