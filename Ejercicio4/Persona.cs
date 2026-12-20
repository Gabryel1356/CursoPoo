using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio4;

public class Persona
{
    public string Edad { get; set; }    

    public void Saludar()
    {
        Console.WriteLine("Hola");
    }   


    public int setEdad(int edad)
    {
        Edad = edad.ToString();
        return edad;
    }   





}
