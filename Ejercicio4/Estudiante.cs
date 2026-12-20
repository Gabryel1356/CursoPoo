using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio4;

public class Estudiante:Persona
{
    public void Estudiar()
    {
        Console.WriteLine("Estoy estudiando");
    }   

    public void VerEdad()
    {
       Console.WriteLine($"Mi edad es: {Edad}");    
    }    

}
