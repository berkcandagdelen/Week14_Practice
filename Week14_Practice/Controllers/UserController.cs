using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace Week14_Practice;

[ApiController]
[Route("api/[controller]")] // => /api/User
public class UserController : ControllerBase
{
    private readonly AppDbContext _context;

    public UserController(AppDbContext context)
    {
        _context = context;
    }

    // Kayıt
    [HttpPost("register")]
    public IActionResult Register([FromBody] User user)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Şifreyi HASHLE
        user.Password = HashPassword(user.Password);

        _context.Users.Add(user);
        _context.SaveChanges();

        return Ok(new { message = "Kayıt başarılı!" });
    }

    // (Kontrol için) Listele - Ödev için şart değil ama test kolay olsun
    [HttpGet]
    public IEnumerable<object> Get() =>
        _context.Users.Select(u => new { u.Id, u.Email });

    private static string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}
