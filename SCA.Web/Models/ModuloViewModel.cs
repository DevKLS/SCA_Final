using SCA.Application.DTOs;
namespace SCA.Web.Models;
public record ModuloViewModel(Modulo Modulo,Tabela Tabela,Acao[] Acoes,Tabela? Historico);
