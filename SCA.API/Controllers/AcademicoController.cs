using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCA.Application.DTOs;
using SCA.Application.Services;
using SCA.Domain.Exceptions;
using SCA.Infrastructure;
using SCA.Infrastructure.Identity;

namespace SCA.API.Controllers;
public record LoginDto([Required,EmailAddress]string Email,[Required]string Senha);
[ApiController,Route("api")]
public class AcademicoController(ScaService sca,Contas contas,UserManager<ApplicationUser> users,SignInManager<ApplicationUser> signIn):ControllerBase
{
    [AllowAnonymous,HttpGet("status")] public IActionResult Status()=>Ok(new{status="ok",sistema="SCA"});
    [AllowAnonymous,HttpPost("login")] public async Task<IActionResult> Login(LoginDto dto)
    {
        var u=await users.FindByEmailAsync(dto.Email);
        if(u==null||!u.Ativo||!(await signIn.CheckPasswordSignInAsync(u,dto.Senha,true)).Succeeded)return Unauthorized();
        return SignIn(await signIn.CreateUserPrincipalAsync(u),IdentityConstants.BearerScheme);
    }
    [Authorize,HttpGet("modulos")] public async Task<IActionResult> Modulos()
    {
        try {var a=await contas.AcessoAsync(User);return Ok(Catalogo.Modulos.Where(x=>a.Permite(x.Perfis)).Select(x=>x with {Acoes=x.Acoes.Where(y=>a.Permite(y.Perfis)).ToArray()}));}
        catch(UnauthorizedAccessException){return Forbid();}
    }
    [Authorize,HttpGet("{modulo}")] public async Task<IActionResult> Listar(string modulo)
    {
        try{return Ok(sca.Listar(modulo,await contas.AcessoAsync(User)));}
        catch(UnauthorizedAccessException){return Forbid();}
        catch(KeyNotFoundException){return NotFound();}
    }
    [Authorize,HttpGet("historicos/resultados")] public async Task<IActionResult> Resultados()
    {
        try{return Ok(sca.Inscricoes(await contas.AcessoAsync(User),true));}
        catch(UnauthorizedAccessException){return Forbid();}
    }
    [Authorize,HttpPost("{modulo}/{acao}")] public async Task<IActionResult> Executar(string modulo,string acao,[FromBody]Dictionary<string,string> dados)
    {
        try{sca.Executar(modulo,acao,dados,await contas.AcessoAsync(User));return Ok(new{mensagem="Operação realizada com sucesso."});}
        catch(UnauthorizedAccessException){return Forbid();}
        catch(KeyNotFoundException){return NotFound();}
        catch(Exception ex) when(ex is RegraNegocioException or ArgumentException or ValidationException){return BadRequest(new{mensagem=ex.Message});}
        catch(DbUpdateException){return Conflict(new{mensagem="Registro duplicado ou vínculo inválido."});}
    }
}
