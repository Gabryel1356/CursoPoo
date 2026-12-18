// See https://aka.ms/new-console-template for more information
// Configuras los canales disponibles
using ejercicio1;

var canales = new List<INotificador>
{
    new NotificadorEmail(),
    new NotificadorSms(),
    new NotificadorPush()
};

var servicio = new ServicioAlertas(canales);

try
{
    servicio.EnviarAlertaMasiva("usuario@ejemplo.com", "Mantenimiento programado a las 10 PM.");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error de validación: {ex.Message}");
}
