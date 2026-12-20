
using Ejercicio6;

const int total = 3;

Persona[] personas = new Persona[total];


for (int i = 0; i < total; i++)
{
    if (i == 0)
    {
        Console.WriteLine($"Ingrese el nombre del Profesor {i + 1}:");
        personas[i] = new Profesor(Console.ReadLine());

    }
    else
    {
        Console.WriteLine($"Ingrese el nombre del Estudiante {i + 1}:");
        personas[i] = new Estudiante(Console.ReadLine());
    }

}

for (int i = 0; i < total; i++)
{
    if (i == 0)
    {
        Profesor profesor = (Profesor)personas[i];
        Console.WriteLine(profesor.ToString());
        profesor.Explicar();

    }
    else
    {
        Estudiante estudiante = (Estudiante)personas[i];
        Console.WriteLine(estudiante.ToString());
        estudiante.Estudiar();
    }

}



