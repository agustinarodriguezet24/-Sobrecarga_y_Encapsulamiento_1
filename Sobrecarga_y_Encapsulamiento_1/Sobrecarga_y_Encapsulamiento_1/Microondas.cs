using System;

namespace SimuladorMicroondas
{
    public class Microondas
    {

        // ATRIBUTOS PRIVADOS
        private int _potencia;
        private int _tiempoSegundos;
        private bool _puertaAbierta;
        private bool _enFuncionamiento;


        // CONSTRUCTOR
        public Microondas(int potencia)
        {
            Potencia = potencia;
            _tiempoSegundos = 0;
            _puertaAbierta = false;
            _enFuncionamiento = false;
        }


        // PROPIEDAD POTENCIA
        public int Potencia
        {
            get { return _potencia; }
            private set { _potencia = value; }
        }


        // PROPIEDAD SOLO LECTURA
        public string PANTALLA_TIEMPO
        {
            get
            {
                int minutos = _tiempoSegundos / 60;
                int segundos = _tiempoSegundos % 60;

                return minutos.ToString("00") + ":" + segundos.ToString("00");
            }
        }


        // PROPIEDADES
        public bool PuertaAbierta
        {
            get { return _puertaAbierta; }
        }

        public bool EnFuncionamiento
        {
            get { return _enFuncionamiento; }
        }


        // AGREGAR TIEMPO SIN PARAMETRO
        public void AgregarTiempo()
        {
            AgregarTiempo(30);
        }


        // AGREGAR TIEMPO CON PARAMETRO
        public void AgregarTiempo(int segundos)
        {
            _tiempoSegundos += segundos;

            if (_tiempoSegundos > 3600)
            {
                _tiempoSegundos = 3600;
            }
        }


        // INICIAR
        public void Iniciar()
        {
            if (_puertaAbierta)
            {
                Console.WriteLine("La puerta esta abierta");
                Console.ReadKey();
                return;
            }

            if (_tiempoSegundos == 0)
            {
                Console.WriteLine("No hay tiempo configurado");
                Console.ReadKey();
                return;
            }

            _enFuncionamiento = true;
        }


        // DETENER
        public void Detener()
        {
            if (_enFuncionamiento)
            {
                _enFuncionamiento = false;
            }
            else
            {
                _tiempoSegundos = 0;
            }
        }


        // ABRIR/CERRAR PUERTA
        public void AbrirCerrarPuerta()
        {
            _puertaAbierta = !_puertaAbierta;

            if (_puertaAbierta && _enFuncionamiento)
            {
                _enFuncionamiento = false;
            }
        }

    }
}