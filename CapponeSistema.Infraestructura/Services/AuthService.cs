using CapponeSistema.Aplicacion.Services;

namespace CapponeSistema.Infraestructura.Services
{
    public class AuthService : IAuthService
    {
        public bool Autenticar(string usuario, string password)
        {
            // Credenciales estipuladas en la fase de análisis
            return usuario == "admin" && password == "Cappone2026";
        }
    }
}