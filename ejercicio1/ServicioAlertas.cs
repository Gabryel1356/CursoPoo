using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio1
{
    public class ServicioAlertas
    {
        private readonly IEnumerable<INotificador> _notificadores;
       
        public ServicioAlertas(IEnumerable<INotificador> notificaciones)
        {
            _notificadores=notificaciones ?? throw new ArgumentNullException(nameof(notificaciones));   

        }
        public void EnviarAlertaMasiva(string destinatario,string mensaje)
        {
            var mensajevalido = new MensajeAlerta(mensaje);
            foreach (var notificador in _notificadores)
            {
                notificador.Enviar(destinatario, mensajevalido);
            }

        }   
    }
}
