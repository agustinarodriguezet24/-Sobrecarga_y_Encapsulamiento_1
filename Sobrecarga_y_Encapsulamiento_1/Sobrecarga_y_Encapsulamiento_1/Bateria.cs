using System;

namespace SimuladorBateria
{
    public class Bateria
    {

        // ATRIBUTOS PRIVADOS
        private int _porcentajeCarga;
        private int _saludBateria;
        private bool _conectadoCargador;
        private bool _modoAhorroEnergia;

        private int _acumuladorCarga;


        // CONSTRUCTOR
        public Bateria()
        {
            _porcentajeCarga = 100;
            _saludBateria = 100;
            _conectadoCargador = false;
            _modoAhorroEnergia = false;
            _acumuladorCarga = 0;
        }


        // PROPIEDAD SOLO LECTURA
        public string ESTADO_TEXTO
        {
            get
            {
                if (_conectadoCargador)
                {
                    return "CARGANDO - BATERIA: " + _porcentajeCarga + "%";
                }

                else
                {
                    return "BATERIA: " + _porcentajeCarga + "%";
                }
            }
        }


        // PROPIEDADES
        public bool ModoAhorroEnergia
        {
            get { return _modoAhorroEnergia; }
        }

        public int SaludBateria
        {
            get { return _saludBateria; }
        }

        // CONECTAR/DESCONECTAR CARGADOR
        public void AlternarCargador()
        {
            _conectadoCargador = !_conectadoCargador;
        }

        // CONSUMIR ENERGIA SIN PARAMETRO
        public void ConsumirEnergia()
        {
            ConsumirEnergia(1);
        }

        // CONSUMIR ENERGIA CON PARAMETRO
        public void ConsumirEnergia(int porcentaje)
        {
            if (_modoAhorroEnergia)
            {
                porcentaje = porcentaje / 2;

                if (porcentaje == 0)
                {
                    porcentaje = 1;
                }
            }

            _porcentajeCarga -= porcentaje;

            if (_porcentajeCarga < 0)
            {
                _porcentajeCarga = 0;
            }

            // ACTIVAR MODO AHORRO
            if (_porcentajeCarga < 20)
            {
                _modoAhorroEnergia = true;
            }

            // DESACTIVAR MODO AHORRO
            if (_porcentajeCarga > 50)
            {
                _modoAhorroEnergia = false;
            }
        }


        // CICLO DE CARGA
        public void CicloDeCarga()
        {

            if (_conectadoCargador)
            {
                if (_porcentajeCarga < _saludBateria)
                {
                    _porcentajeCarga += 5;
                    _acumuladorCarga += 5;

                    if (_porcentajeCarga > _saludBateria)
                    {
                        _porcentajeCarga = _saludBateria;
                    }


                    // DESGASTE DE HARDWARE
                    if (_acumuladorCarga >= 100)
                    {
                        _saludBateria--;

                        if (_saludBateria < 0)
                        {
                            _saludBateria = 0;
                        }

                        _acumuladorCarga = 0;

                    }
                }
            }

            // DESACTIVAR MODO AHORRO
            if (_porcentajeCarga > 50)
            {
                _modoAhorroEnergia = false;

            }

        }
    }
}