using System;

namespace SimuladorInvernadero
{
    public class Invernadero
    {

        // ATRIBUTOS PRIVADOS
        private string _nombreSector;
        private int _temperaturaActual;
        private int _humedadSuelo;
        private bool _sistemaRiegoActivo;
        private bool _calefaccionActiva;
        private string _tipoCultivo;


        // CONSTRUCTOR
        public Invernadero(string nombreSector, string tipoCultivo)
        {
            NombreSector = nombreSector;
            TipoCultivo = tipoCultivo.ToUpper();

            _temperaturaActual = 25;
            _humedadSuelo = 50;
            _sistemaRiegoActivo = false;
            _calefaccionActiva = false;
        }


        // PROPIEDADES
        public string NombreSector
        {
            get { return _nombreSector; }
            private set { _nombreSector = value; }
        }

        public string TipoCultivo
        {
            get { return _tipoCultivo; }
            private set { _tipoCultivo = value; }
        }


        // PROPIEDAD REPORTE
        public string REPORTE_ESTADO
        {
            get
            {
                string alerta = "PARAMETROS OK";

                if (TipoCultivo == "TROPICAL")
                {
                    if (_humedadSuelo < 60)
                    {
                        alerta = "BAJA HUMEDAD";
                    }
                }
                else if (TipoCultivo == "DESERTICO")
                {
                    if (_humedadSuelo > 20)
                    {
                        alerta = "HUMEDAD ALTA";
                    }
                }

                return "SECTOR: " + NombreSector.ToUpper() +
                       " - CULTIVO: " + TipoCultivo +
                       " - ALERTA: " + alerta;
            }
        }

        public int TemperaturaActual
        {
            get { return _temperaturaActual; }
        }

        public int HumedadSuelo
        {
            get { return _humedadSuelo; }
        }

        public bool SistemaRiegoActivo
        {
            get { return _sistemaRiegoActivo; }
        }

        public bool CalefaccionActiva
        {
            get { return _calefaccionActiva; }
        }


        // SIMULAR CLIMA SIN PARAMETROS
        public void SimularClima()
        {
            _humedadSuelo -= 5;
            _temperaturaActual += 1;

            if (_humedadSuelo < 0)
            {
                _humedadSuelo = 0;
            }
        }


        // SIMULAR CLIMA CON PARAMETROS
        public void SimularClima(int humedad, int temperatura)
        {
            _humedadSuelo = humedad;
            _temperaturaActual = temperatura;

            if (_humedadSuelo > 100)
            {
                _humedadSuelo = 100;
            }

            if (_humedadSuelo < 0)
            {
                _humedadSuelo = 0;
            }
        }


        // CONTROL AUTOMATICO
        public void ControlAutomatico()
        {
            if (TipoCultivo == "TROPICAL")
            {
                if (_humedadSuelo < 60)
                {
                    _sistemaRiegoActivo = true;
                }
                else
                {
                    _sistemaRiegoActivo = false;
                }

                if (_temperaturaActual < 20)
                {
                    _calefaccionActiva = true;
                }
                else
                {
                    _calefaccionActiva = false;
                }
            }
            else if (TipoCultivo == "DESERTICO")
            {
                if (_humedadSuelo > 20)
                {
                    _sistemaRiegoActivo = false;
                }

                if (_temperaturaActual < 25)
                {
                    _calefaccionActiva = true;
                }
                else
                {
                    _calefaccionActiva = false;
                }
            }


            // BLOQUEO DE EMERGENCIA
            if (_humedadSuelo == 100)
            {
                _sistemaRiegoActivo = false;
            }

            if (_temperaturaActual > 45)
            {
                _calefaccionActiva = false;
            }

        }
    }
}
