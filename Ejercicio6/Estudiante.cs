using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio6;

public class Estudiante : Persona
{
    public Estudiante(string nombre) : base(nombre)
    {
       
    }
    public void Estudiar()
    {
        Console.WriteLine("Estoy estudiando");
    }   


}
