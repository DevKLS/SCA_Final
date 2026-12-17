using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCA.Application.DTOs;
using SCA.Application.Services;
using SCA.Domain.Exceptions;
using SCA.Infrastructure;
using SCA.Web.Models;
using System.ComponentModel.DataAnnotations;

namespace SCA.Web.Controllers;
[Authorize]
public class HomeController(ScaService sca,Contas contas) : Controller
{
    public async Task<IActionResult> Index()
    {
        try{var a=await contas.AcessoAsync(User);ViewBag.Perfil=a.Perfil;return View(Catalogo.Modulos.Where(x=>a.Permite(x.Perfis)).ToArray());}
        catch(UnauthorizedAccessException){return Forbid();}
    }
    [HttpGet] public async Task<IActionResult> Modulo(string id)
    {
        try
        {
            var a=await contas.AcessoAsync(User);var m=Catalogo.Obter(id,a);
            return View(new ModuloViewModel(m,sca.Listar(id,a),m.Acoes.Where(x=>a.Permite(x.Perfis)).ToArray(),id=="historicos"?sca.Inscricoes(a,true):null));
        }
        catch(UnauthorizedAccessException){return Forbid();}
        catch(KeyNotFoundException){return NotFound();}
    }
    [HttpPost] public async Task<IActionResult> Executar(string modulo,string acao)
    {
        try
        {
            var a=await contas.AcessoAsync(User);
            var valores=Request.Form.Where(x=>x.Key!="modulo"&&x.Key!="acao"&&x.Key!="__RequestVerificationToken").ToDictionary(x=>x.Key,x=>x.Value.ToString());
            sca.Executar(modulo,acao,valores,a);TempData["Sucesso"]="Operação realizada com sucesso.";
        }
        catch(UnauthorizedAccessException){return Forbid();}
        catch(Exception ex) when(ex is RegraNegocioException or ArgumentException or ValidationException or KeyNotFoundException)
        {TempData["Erro"]=ex.Message;}
        catch(DbUpdateException){TempData["Erro"]="Não foi possível gravar. Confira os vínculos e os identificadores.";}
        return RedirectToAction(nameof(Modulo),new{id=modulo});
    }
    [AllowAnonymous] public IActionResult Error()=>View();
}
