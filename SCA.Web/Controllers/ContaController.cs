using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SCA.Infrastructure;
using SCA.Infrastructure.Identity;

namespace SCA.Web.Controllers;
public class ContaController(SignInManager<ApplicationUser> signIn,UserManager<ApplicationUser> users,Contas contas) : Controller
{
    [AllowAnonymous,HttpGet] public IActionResult Entrar()=>View();
    [AllowAnonymous,HttpPost] public async Task<IActionResult> Entrar(string email,string senha)
    {
        var u=await users.FindByEmailAsync(email??"");
        if(u!=null && u.Ativo && (await signIn.PasswordSignInAsync(u,senha??"",false,true)).Succeeded)
            return RedirectToAction("Index","Home");
        ViewBag.Erro="Credenciais inválidas ou conta bloqueada.";return View();
    }
    [Authorize,HttpPost] public async Task<IActionResult> Sair(){await signIn.SignOutAsync();return RedirectToAction(nameof(Entrar));}
    [AllowAnonymous] public IActionResult Negado()=>View();
    [Authorize(Roles="Admin"),HttpGet] public IActionResult Criar()=>View();
    [Authorize(Roles="Admin"),HttpPost] public async Task<IActionResult> Criar(string nome,string email,string senha,string perfil,int? vinculo)
    {
        try{await contas.CriarAsync(nome,email,senha,perfil,vinculo,await contas.AcessoAsync(User));TempData["Sucesso"]="Conta criada.";return RedirectToAction(nameof(Criar));}
        catch(ArgumentException ex){ViewBag.Erro=ex.Message;return View();}
    }
}
