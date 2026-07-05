using System;

namespace SimuladorAutomovil
{
    class ProgramAutomovil
    {

        static void Main(string[] args)
        {

            Console.Write("Ingrese la marca: ");
            string marca = Console.ReadLine();

            Console.Write("Es automatico? (s/n): ");
            string respuesta = Console.ReadLine();


            bool cajaAutomatica = respuesta.ToLower() == "s";

            Automovil auto = new Automovil(marca, cajaAutomatica);

            int opcion = -1;



            while (opcion != 0)
            {

                Console.Clear();

                Console.WriteLine("===== SIMULADOR =====");
                Console.WriteLine("IDENTIFICADOR: " + auto.IDENTIFICADOR);


                if (auto.MotorEncendido)
                {
                    Console.WriteLine("Motor: ON");
                }
                else
                {
                    Console.WriteLine("Motor: OFF");
                }


                Console.WriteLine("Velocidad: " + auto.VelocidadActual + " km/h");


                if (auto.ModoCrucero)
                {
                    Console.WriteLine("Modo Crucero: ACTIVO");

                }
                else
                {
                    Console.WriteLine("Modo Crucero: INACTIVO");

                }


                Console.WriteLine();
                Console.WriteLine("1 - Encender/Apagar");
                Console.WriteLine("2 - Acelerar +10");
                Console.WriteLine("3 - Acelerar con valor");
                Console.WriteLine("4 - Frenar total");
                Console.WriteLine("5 - Frenar con valor");
                Console.WriteLine("6 - Activar crucero");
                Console.WriteLine("0 - Salir");


                Console.Write("Opcion: ");
                opcion = Convert.ToInt32(Console.ReadLine());


                switch (opcion)
                {

                    case 1:
                        auto.EncenderApagar();
                        break;

                    case 2:
                        auto.Acelerar();
                        break;

                    case 3:
                        Console.Write("Cuantos km/h desea acelerar?: ");
                        int acelerar = Convert.ToInt32(Console.ReadLine());
                        auto.Acelerar(acelerar);
                        break;

                    case 4:
                        auto.Frenar();
                        break;

                    case 5:
                        Console.Write("Cuantos km/h desea frenar?: ");
                        int frenar = Convert.ToInt32(Console.ReadLine());
                        auto.Frenar(frenar);
                        break;

                    case 6:
                        auto.ActivarCrucero();
                        break;

                }
            }
        }
    }
}