using System;

namespace SimuladorAutomovil
{
    public class Automovil
    {

        // ATRIBUTOS PRIVADOS
        private string _marca;
        private bool _motorEncendido;
        private int _velocidadActual;
        private bool _cajaAutomatica;
        private bool _modoCrucero;


        // CONSTRUCTOR
        public Automovil(string marca, bool cajaAutomatica)
        {
            Marca = marca;
            CajaAutomatica = cajaAutomatica;

            _motorEncendido = false;
            _velocidadActual = 0;
            _modoCrucero = false;
        }


        // PROPIEDADES
        public string Marca
        {
            get { return _marca; }
            private set { _marca = value; }
        }

        public bool CajaAutomatica
        {
            get { return _cajaAutomatica; }
            private set { _cajaAutomatica = value; }
        }


        // PROPIEDAD IDENTIFICADOR
        public string IDENTIFICADOR
        {
            get
            {
                string tipoCaja;

                if (CajaAutomatica)
                {
                    tipoCaja = "AUTO";
                }
                else
                {
                    tipoCaja = "MAN";
                }

                return Marca.Substring(0, 3).ToUpper() + "-" + tipoCaja + "-" + DateTime.Now.Year;
            }
        }

        public bool MotorEncendido
        {
            get { return _motorEncendido; }
        }

        public int VelocidadActual
        {
            get { return _velocidadActual; }
        }

        public bool ModoCrucero
        {
            get { return _modoCrucero; }
        }


        // ENCENDER/APAGAR
        public void EncenderApagar()
        {
            _motorEncendido = !_motorEncendido;

            if (!_motorEncendido)
            {
                _velocidadActual = 0;
                _modoCrucero = false;
            }
        }


        // ACELERAR SIN PARAMETRO
        public void Acelerar()
        {
            Acelerar(10);
        }


        // ACELERAR CON PARAMETRO
        public void Acelerar(int kmh)
        {
            if (!_motorEncendido)
            {
                Console.WriteLine("El motor esta apagado");
                Console.ReadKey();
                return;
            }

            int velocidadMaxima;

            if (CajaAutomatica)
            {
                velocidadMaxima = 220;
            }
            else
            {
                velocidadMaxima = 180;
            }

            _velocidadActual += kmh;

            if (_velocidadActual > velocidadMaxima)
            {
                _velocidadActual = velocidadMaxima;
            }
        }


        // FRENAR SIN PARAMETRO
        public void Frenar()
        {
            if (!_motorEncendido)
            {
                Console.WriteLine("El motor esta apagado");
                Console.ReadKey();
                return;
            }

            _velocidadActual = 0;
            _modoCrucero = false;
        }


        // FRENAR CON PARAMETRO
        public void Frenar(int kmh)
        {
            if (!_motorEncendido)
            {
                Console.WriteLine("El motor esta apagado");
                Console.ReadKey();
                return;
            }

            _velocidadActual -= kmh;

            if (_velocidadActual < 0)
            {
                _velocidadActual = 0;
            }

            _modoCrucero = false;
        }


        // ACTIVAR CRUCERO
        public void ActivarCrucero()
        {
            if (_velocidadActual > 60)
            {
                _modoCrucero = true;
            }
            else
            {
                Console.WriteLine("Necesitas mas de 60 km/h");
                Console.ReadKey();
            }
        }

    }
}