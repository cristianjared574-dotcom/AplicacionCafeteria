using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prySistema_Cafeteria_Bebidas.cafeteria
{
    internal class Bebidas
    {
        //Definir atributos
        protected string nombre_Bebida;
        protected string tamano;
        protected float precio;

        //constructor
        public Bebidas(string _nombre_bebida, string _tamaño, float _precio)
        {
            this.nombre_Bebida = _nombre_bebida;
            this.tamano = _tamaño;
            this.precio = _precio;
        }

        //propiedades
        public string Nombre
        {
            get { return nombre_Bebida; }
            set { nombre_Bebida = value; }
        }
        public string Tamaño
        {
            get { return tamano; }
            set { tamano = value; }
        }
        public float Precio
        {
            get { return precio; }
            set
            {
                if (value > 0)
                {
                    precio = value;
                }
            }
        }

        //Metodo de preparacion de bebida
        public virtual string preparar()
        {
            string mensaje = "Preparando tu bebida " + nombre_Bebida + " tamaño " + tamano;
            return mensaje;
        }

        //Metodo del descuento
        public virtual void AplicarDescuento(float porcentaje)
        {
            float descuento = 0;
            descuento = precio * porcentaje / 100;
            precio = precio - descuento;

        }
        //Metodo de la descripcion del pedido
        public virtual string MostrarDescripcion()
        {
            string descripcion = "Esto es un " + nombre_Bebida + " tamaño " + tamano + " con un costo de " + precio;
            return descripcion;
        }
    }
}

