using System.Security.Claims;
using EPYO2.Data;
using EPYO2.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EPYO2.Controllers
{
    public class ContaController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<Pessoa> _passwordHasher;

        public ContaController(AppDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<Pessoa>();
        }

        // GET: /Conta/Login
        [HttpGet]
        public IActionResult Login()
        {
            // Se o usuário já estiver autenticado, manda direto para a Home
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: /Conta/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string senha)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            {
                ViewBag.Erro = "Informe seu e-mail e sua senha.";
                return View();
            }

            try
            {
                var emailNormalizado = email.Trim().ToLower();
                var pessoa = await _context.Pessoas
                    .FirstOrDefaultAsync(p => p.Email.ToLower() == emailNormalizado);

                if (pessoa == null)
                {
                    ViewBag.Erro = "E-mail ou senha inválidos.";
                    return View();
                }

                // Verifica a senha digitada contra o hash salvo no banco
                var resultadoSenha = _passwordHasher.VerifyHashedPassword(pessoa, pessoa.Senha, senha);
                if (resultadoSenha == PasswordVerificationResult.Failed)
                {
                    ViewBag.Erro = "E-mail ou senha inválidos.";
                    return View();
                }

                // Monta os dados da sessão (Claims)
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, pessoa.Id.ToString()),
                    new Claim(ClaimTypes.Name, $"{pessoa.Nome} {pessoa.Sobrenome}"),
                    new Claim(ClaimTypes.Email, pessoa.Email),
                    new Claim("Apelido", pessoa.Apelido)
                };

                var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identidade);

                // Grava o cookie de autenticação no navegador
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                    });

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao conectar ao banco de dados: " + ex.Message;
                return View();
            }
        }

        // GET: /Conta/Cadastro
        [HttpGet]
        public IActionResult Cadastro()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: /Conta/Cadastro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastro(Pessoa model, string confirmarSenha)
        {
            try
            {
                // Validações básicas para garantir integridade no MySQL
                if (string.IsNullOrWhiteSpace(model.Nome) ||
                    string.IsNullOrWhiteSpace(model.Sobrenome) ||
                    string.IsNullOrWhiteSpace(model.Apelido) ||
                    string.IsNullOrWhiteSpace(model.Cpf) ||
                    string.IsNullOrWhiteSpace(model.Email) ||
                    string.IsNullOrWhiteSpace(model.Senha))
                {
                    ViewBag.Erro = "Preencha todos os campos obrigatórios.";
                    return View(model);
                }

                if (model.Senha.Length < 6)
                {
                    ViewBag.Erro = "A senha deve ter pelo menos 6 caracteres.";
                    return View(model);
                }

                if (model.Senha != confirmarSenha)
                {
                    ViewBag.Erro = "As senhas não coincidem.";
                    return View(model);
                }

                model.Email = model.Email.Trim().ToLower();
                model.Cpf = model.Cpf.Trim();

                // Verifica se já existe e-mail ou CPF cadastrado
                bool emailExiste = await _context.Pessoas.AnyAsync(p => p.Email.ToLower() == model.Email);
                if (emailExiste)
                {
                    ViewBag.Erro = "Este e-mail já está cadastrado.";
                    return View(model);
                }

                bool cpfExiste = await _context.Pessoas.AnyAsync(p => p.Cpf == model.Cpf);
                if (cpfExiste)
                {
                    ViewBag.Erro = "Este CPF já está cadastrado.";
                    return View(model);
                }

                // Criptografa a senha antes de salvar no banco
                model.Senha = _passwordHasher.HashPassword(model, model.Senha);

                _context.Pessoas.Add(model);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Conta criada com sucesso! Faça login para acessar o EPYO.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Erro = "Erro ao realizar cadastro: " + ex.Message;
                return View(model);
            }
        }

        // POST: /Conta/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}