using prySistema_Cafeteria_Bebidas.cafeteria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplicacionCafeteria.Cafeteria
{
    internal class BebidaRefrescante : Bebidas
    {

        private float CantidadAzucar;
        private string tipoEnvase;

        public float cantidadAzucar
        {
            get { return CantidadAzucar; }
            set
            {
                if (value > 0)
                {
                    CantidadAzucar = value;
                }
            }
        }

        public BebidaRefrescante(string _nombre, string _tamano, float _precio, float cantidad_azucar, string tipo_envase) : base(_nombre, _tamano, _precio)
        {
            CantidadAzucar = cantidad_azucar    ;
            tipoEnvase = tipo_envase;
        }

        public string TipoEnvase
        {
            get { return tipoEnvase; }
            set { tipoEnvase = value; }
        }
        public override string preparar()
        {
            return "Preparando tu bebida : " + nombre_Bebida +  " Tamaño: " + tamano +", con "+ cantidadAzucar+ "gramos de azucar, en un envase de " + tipoEnvase;
        }

        public override string MostrarDescripcion()
        {
            return "Bebida refrescante: " + ". Tamaño:" + tamano;
        }


    }
}
