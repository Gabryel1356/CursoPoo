using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio6;

public class Persona
{
    public string Nombre { get; set; }

    public Persona(string nombre)
    {
        Nombre = nombre;
    }


    public override string ToString()
    { 
        return($"Hola mi nombre es: {Nombre}");  
    }

}
