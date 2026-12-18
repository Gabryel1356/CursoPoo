using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroduccionClases;

public  class Empresa
{
	private string  nombre;


	public string Nombre
    {		
		get { return nombre; }
		set {if(string.IsNullOrEmpty(value))
				Console.WriteLine("El nombre no puede ser nulo o vacío.");
			else
				nombre = value.ToUpper(); }
	}

}
