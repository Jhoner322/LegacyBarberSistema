namespace CapponeSistema.Aplicacion.Services
{
    public interface IAuthService
    {
        bool Autenticar(string usuario, string password);
    }
}