using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio6;

public class Profesor : Persona 
{

    public Profesor(string nombre) : base(nombre)
    {

    }   

    public void Explicar()
    {
        Console.WriteLine("Estoy explicando");
    }   
}
