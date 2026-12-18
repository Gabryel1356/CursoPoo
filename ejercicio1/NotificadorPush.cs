using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio1
{
    public class NotificadorPush : INotificador
    {
        public void Enviar(string destinatario, MensajeAlerta mensaje)
        {
            Console.WriteLine($"[PUSH] Enviado a {destinatario}: {mensaje.Contenido}");
        }
    }
}
