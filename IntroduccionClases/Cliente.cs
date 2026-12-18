using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroduccionClases;

public class Cliente
{
    private int idCliente;
    public string nombre;
    public string direccion;
    public string telefono;

    public Cliente()
    {
        nombre = "pase por el constructor sin parametros    ";
    }


    public Cliente( string direccion, string telefono, string nombre)
    {
        this.nombre = nombre;
        this.direccion = direccion;
        this.telefono = telefono;
    }    

    public string MostrarInformacion(bool mayusculas)
    {
        var informacion = concatenarInformacion();  
        if(mayusculas)
            informacion = convertirMayusculas(informacion);
            
        else
            informacion = convertirMinusculas(informacion);

        return informacion;
     
    }

    public string concatenarInformacion()
    {
        return $"Nombre: {nombre}, Direccion: {direccion}, Telefono: {telefono}";
    }

    public string convertirMayusculas(string texto)
    {
        return texto.ToUpper();
    }

    public string convertirMinusculas(string texto)
    {
        return texto.ToLower();
    }   





}

