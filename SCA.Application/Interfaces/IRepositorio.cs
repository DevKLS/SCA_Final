namespace SCA.Application.Interfaces;
public interface IRepositorio
{
    IQueryable<T> Consultar<T>() where T:class;
    void Adicionar<T>(T entidade) where T:class;
    void Remover<T>(T entidade) where T:class;
    void Executar(Action acao);
}
