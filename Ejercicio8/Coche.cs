using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio8
{
    public class Coche : IVehiculo
    {
        public int CantidadGas { get; set; }    

        public Coche(int cantidadGas)
        {
            CantidadGas = cantidadGas;  
        }

        public void Conducir()
        {
            if(CantidadGas>0)
            {
                Console.WriteLine("Estoy conduciendo");
                CantidadGas--;
            }
            else
            {
                Console.WriteLine("No puedo conducir, me quede sin gasolina");
            }

        }

        public bool Repostar(int cantidadGas)
        {
            if(cantidadGas>0)
            {
                CantidadGas += cantidadGas;
                return true;
            }
            else
            {
                Console.WriteLine("No se puede repostar, cantidad inválida");
                return false;
            }
        }
    }
}
    
 