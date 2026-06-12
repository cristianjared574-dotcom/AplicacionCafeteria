using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prySistema_Cafeteria_Bebidas.cafeteria
{
    internal class BebidaFria : Bebidas
    {
        //atributo
        private int Cantidad_Hielo;

        //propiedades
        public int CantidadHielo
        {
            get { return Cantidad_Hielo; }
            set
            {
                if (value > 0)
                {
                    Cantidad_Hielo = value;
                }
            }
        }

        // constructor
        public BebidaFria(string _nombreBebida, string _tamano, float _precio, int _cantidadHielo) : base(_nombreBebida, _tamano, _precio)
        {
            CantidadHielo = _cantidadHielo;
        }

        // metodo
        public override string preparar()
        {
            return "Preparando tu bebida: " + nombre_Bebida + " Fria con una cantidad de " + CantidadHielo + " cubos de hielo, tamaño:" + tamano + " con un costo de $" + precio;
        }
        public override string MostrarDescripcion()
        {
            return "Bebida Fria: " + nombre_Bebida + ". Tamaño: " + tamano;
        }
    }
}

