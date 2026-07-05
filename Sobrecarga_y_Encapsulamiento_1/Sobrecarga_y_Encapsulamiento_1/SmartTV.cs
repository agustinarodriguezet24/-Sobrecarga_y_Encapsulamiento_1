using System;

namespace SimuladorSmartTV
{

    public class SmartTV
    {

        // ATRIBUTOS PRIVADOS
        private string _marca;
        private int _pulgadas;
        private bool _encendido;
        private int _canalActual;
        private int _volumen;
        private bool _esPremium;


        // CONSTRUCTOR
        public SmartTV(string marca, int pulgadas, bool esPremium)
        {
            Marca = marca;
            Pulgadas = pulgadas;
            EsPremium = esPremium;

            _encendido = false;
            _canalActual = 1;
            _volumen = 20;
        }


        // PROPIEDADES
        public string Marca
        {
            get { return _marca; }
            private set { _marca = value; }
        }

        public int Pulgadas
        {
            get { return _pulgadas; }
            private set { _pulgadas = value; }
        }

        public bool EsPremium
        {
            get { return _esPremium; }
            private set { _esPremium = value; }
        }


        // PROPIEDAD SOLO LECTURA
        public string CODIGO_CONFIG
        {
            get
            {
                string tipoPlan;

                if (EsPremium)
                {
                    tipoPlan = "PREM";
                }
                else
                {
                    tipoPlan = "STD";
                }

                return Marca.ToUpper() + "-" + Pulgadas + "-" + tipoPlan;
            }
        }

        public bool Encendido
        {
            get { return _encendido; }
        }

        public int CanalActual
        {
            get { return _canalActual; }
        }

        public int Volumen
        {
            get { return _volumen; }
        }


        // POWER
        public void Power()
        {
            _encendido = !_encendido;
        }


        // CAMBIAR CANAL SIN PARAMETRO
        public void CambiarCanal()
        {
            if (!_encendido)
            {
                Console.WriteLine("La TV esta apagada");
                Console.ReadKey();
                return;
            }

            int maximo;

            if (EsPremium)
            {
                maximo = 500;
            }
            else
            {
                maximo = 100;
            }

            _canalActual++;

            if (_canalActual > maximo)
            {
                _canalActual = 1;
            }
        }


        // CAMBIAR CANAL CON PARAMETRO
        public void CambiarCanal(int canal)
        {
            if (!_encendido)
            {
                Console.WriteLine("La TV esta apagada");
                Console.ReadKey();
                return;
            }

            int maximo;

            if (EsPremium)
            {
                maximo = 500;
            }
            else
            {
                maximo = 100;
            }

            if (canal >= 1 && canal <= maximo)
            {
                _canalActual = canal;
            }
        }


        // REGULAR VOLUMEN
        public void RegularVolumen(bool subir)
        {
            if (!_encendido)
            {
                Console.WriteLine("La TV esta apagada");
                Console.ReadKey();
                return;
            }

            if (subir)
            {
                _volumen += 2;

                if (_volumen > 100)
                {
                    _volumen = 100;
                }
            }
            else
            {
                _volumen -= 2;

                if (_volumen < 0)
                {
                    _volumen = 0;
                }
            }

        }
    }
}