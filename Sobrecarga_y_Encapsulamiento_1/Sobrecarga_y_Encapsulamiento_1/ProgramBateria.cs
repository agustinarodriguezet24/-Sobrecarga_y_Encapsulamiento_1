using System;

namespace SimuladorBateria
{
    class Program
    {
        static void Main(string[] args)
        {

            Bateria bateria = new Bateria();

            int opcion = -1;


            while (opcion != 0)
            {
                Console.Clear();

                Console.WriteLine("===== SMARTPHONE =====");

                Console.WriteLine(bateria.ESTADO_TEXTO);

                if (bateria.ModoAhorroEnergia)
                {
                    Console.WriteLine("Modo ahorro: ACTIVO");
                }
                else
                {
                    Console.WriteLine("Modo ahorro: INACTIVO");
                }


                Console.WriteLine("Salud bateria: " + bateria.SaludBateria + "%");


                Console.WriteLine();
                Console.WriteLine("1 - Conectar/Desconectar cargador");
                Console.WriteLine("2 - Consumir energia en reposo");
                Console.WriteLine("3 - Abrir app pesada");
                Console.WriteLine("4 - Simular carga");
                Console.WriteLine("0 - Salir");


                Console.Write("Opcion: ");
                opcion = Convert.ToInt32(Console.ReadLine());


                switch (opcion)
                {

                    case 1:
                        bateria.AlternarCargador();
                        break;

                    case 2:
                        bateria.ConsumirEnergia();
                        break;

                    case 3:
                        Console.Write("Cuanta bateria consume?: ");
                        int consumo = Convert.ToInt32(Console.ReadLine());

                        bateria.ConsumirEnergia(consumo);
                        break;

                    case 4:
                        bateria.CicloDeCarga();
                        break;

                }

            }
        }
    }
}