using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio9
{
    public abstract class Animal
    {
        public string Nombre { get; set; } = string.Empty;      

        public string setNombre(string nombre)
        {
            Nombre = nombre;
            return nombre;
        }   

        public string getNombre()
        {
            return Nombre;
        }   

        public abstract void Comer();
    }
}
