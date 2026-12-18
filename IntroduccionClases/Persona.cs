using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroduccionClases
{
    public class Persona
    {
        public string nombre { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string direccion { get; set; } = string.Empty;

        public string telefono { get; set; } = string.Empty;

        protected string clave = "#5533";



        public string MostrarInformacion()
        {
            return $"info";
        }

    }


}
