using Repository;

namespace Model;

public class Pessoa
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public int Idade { get; set; }
    public string Faixa { get; set; }
    public int Grau { get; set; }

    public Pessoa()
    {
        Nome = "Sem nome";
        Idade = 0;
        Faixa = "Sem faixa";
        Grau = 0;
    }

    public Pessoa(string nome, int idade, int grau, string faixa)
    {
        Nome = nome;
        Idade = idade;
        Grau = grau;
        Faixa = faixa;
        RepositoryPessoa.Criar(this);
    }
}