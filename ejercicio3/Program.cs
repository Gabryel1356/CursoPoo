using ejercicio3;

int total = 3;
Persona[] personas = new Persona[total];

for (int i = 0; i < total; i++)
{
    Console.WriteLine($"Ingrese el nombre de la persona {i + 1}:");
    personas[i] = new Persona(Console.ReadLine());
}

for (int i = 0; i < total; i++)
{
    Console.WriteLine(personas[i].ToString());
}