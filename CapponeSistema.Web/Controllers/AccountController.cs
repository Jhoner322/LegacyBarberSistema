using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using CapponeSistema.Infraestructura.Data;
using CapponeSistema.Dominio.Models;

namespace CapponeSistema.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly CapponeDbContext _context;

        public AccountController(CapponeDbContext context)
        {
            _context = context;
        }

        public IActionResult Registro() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(string nombre, string email, string password, string telefono)
        {
            if (await _context.ClientesUsers.AnyAsync(u => u.Email == email))
            {
                ModelState.AddModelError("", "El correo electrónico ya se encuentra registrado.");
                return View();
            }

            var nuevoUsuario = new ClienteUser
            {
                Nombre = nombre,
                Email = email,
                Password = password, // Contraseña directa para pruebas rápidas de laboratorio
                Telefono = telefono
            };

            _context.ClientesUsers.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Login));
        }

        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            var usuario = await _context.ClientesUsers
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

            if (usuario == null)
            {
                ModelState.AddModelError("", "Correo o contraseña incorrectos.");
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nombre),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim("Telefono", usuario.Telefono)
            };

            var identity = new ClaimsIdentity(claims, "ClienteAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("ClienteAuth", principal);

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("ClienteAuth");
            return RedirectToAction("Index", "Home");
        }
    }
}