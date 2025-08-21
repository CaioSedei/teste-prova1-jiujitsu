using Model;
using Repository;

namespace Controller;

public class ControllerPessoa
{
    public static void Sicronizar()
    {
        RepositoryPessoa.Sicronizar();
    }
    public static void Criar(string nome, int idade, int grau, string faixa)
    {
        new Pessoa(nome, idade, grau, faixa);
    }
    public static List<Pessoa> Listar()
    {
        return RepositoryPessoa.Listar();
    }
    public static void Alterar(int index, string nome, int idade)
    {
        RepositoryPessoa.Alterar(index, nome, idade);
    }
    public static void AlterarGraduacao(int index, int grau, string faixa)
    {
        RepositoryPessoa.AlterarGraduacao(index,grau, faixa);
    }
    
    public static void Deletar(int index)
    {
        RepositoryPessoa.Deletar(index);
    }
}