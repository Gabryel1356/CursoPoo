using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio8
{
    public interface IVehiculo
    {
        void Conducir();
        bool Repostar( int cantidadGas);
    }
}
