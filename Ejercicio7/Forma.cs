using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio7
{
    public class Forma
    {
        public Ubicacion c { get; set; } =new Ubicacion();

        public string Tostring()
        {
            return $"La forma esta en la ubicacion: ({c._x},{c._y})";
        }

        public double Area()
        {
            return 0.00;
        }   

        public double Perimetro()
        {
            return 0.00;
        }   



    }
}
