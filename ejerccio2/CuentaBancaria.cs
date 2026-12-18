using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text;

namespace ejerccio2;

public class CuentaBancaria
{
    public string titular { get; set; } 
    public decimal saldo { get; private set; }

    //constructor
    public CuentaBancaria(string titular, decimal saldoInicial)
    {
        this.titular = titular;
        this.saldo = saldoInicial;
    }

    public decimal Depositar(decimal cantidad)
    {
        if (cantidad <= 0)
        {
            throw new ArgumentException("La cantidad a depositar debe ser mayor que cero.");
        }
        saldo += cantidad;

        return saldo;
    }


    public void Retirar(decimal cantidad)
    {
        if (cantidad <= 0)
        {
            throw new ArgumentException("La cantidad a retirar debe ser mayor que cero.");
        }
        if (cantidad > saldo)
        {
            throw new InvalidOperationException("Fondos insuficientes para realizar el retiro.");
        }
        saldo -= cantidad;
    }

    public void MostrarSaldo()
    {
        Console.WriteLine($"Titular: {titular}, Saldo: {saldo:C}");
    }   


}
