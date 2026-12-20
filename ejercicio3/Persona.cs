using System;
using System.Collections.Generic;
using System.Text;

namespace ejercicio3;

public  class Persona
{
    public string Nombre { get; set; }
    
    public Persona(string nombre)
    {
        Nombre = nombre;
    }


    public override string ToString()
    {
       return $"hola mi Nombre es: {Nombre}";  
    }

    ~Persona()
    {
        Nombre = string.Empty;
    }

}
