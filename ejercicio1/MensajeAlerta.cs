using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio1
{
    public class MensajeAlerta
    {

        public string Contenido { get; }

        public MensajeAlerta(string contenido)
        {
            if (string.IsNullOrWhiteSpace(contenido))
            {
                throw new ArgumentException("El mensaje no puede estar vacío.", nameof(contenido));
            }

            if (contenido.Length > 160)
            {
                throw new ArgumentException("El mensaje no puede superar los 160 caracteres.", nameof(contenido));
            }

            Contenido = contenido;
        }
    }
}
