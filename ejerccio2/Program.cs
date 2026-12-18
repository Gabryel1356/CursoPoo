using ejerccio2;
using System;

// 1. USAMOS EL MOLDE PARA CREAR OBJETOS REALES (Instanciar con 'new')
CuentaBancaria cuenta1 = new CuentaBancaria("Carlos", 500);
CuentaBancaria cuenta2 = new CuentaBancaria("Ana", 1200);


try
{
    cuenta1.Depositar(200);
    cuenta1.MostrarSaldo(); // S/ 700

    cuenta1.Retirar(1000);  // Aquí saltará el throw porque no hay fondos
}
catch (Exception ex)
{
    Console.WriteLine($"Operación rechazada: {ex.Message}");
}