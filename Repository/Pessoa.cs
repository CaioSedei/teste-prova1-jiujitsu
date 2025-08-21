using Model;
using MySqlConnector;
namespace Repository;

//mudar as classe e o banco de dados

public class RepositoryPessoa
{
    static List<Pessoa> pessoas = [];
    private static MySqlConnection conexao = new MySqlConnection();

    public static void InitConexao()
    {
        string info = "server=localhost;database=jiujitsu;user id=root;password=''";
        conexao = new MySqlConnection(info);
        try
        {
            conexao.Open();
        }
        catch (System.Exception)
        {
            MessageBox.Show("Erro ao conectar ao banco");
        }

    }
    public static void CloseConexao()
    {
        conexao.Close();
    }

    public static List<Pessoa> Sicronizar()
    {
        InitConexao();
        string query = "SELECT * FROM aluno";
        MySqlCommand command = new MySqlCommand(query, conexao);
        MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            Pessoa pessoa = new Pessoa();
            pessoa.Id = Convert.ToInt32(reader["id"].ToString());
            pessoa.Nome = reader["nome"].ToString() ?? "Sem nome";
            pessoa.Idade = Convert.ToInt32(reader["idade"].ToString());
            pessoa.Grau = Convert.ToInt32(reader["grau"].ToString());
            pessoa.Faixa = reader["faixa"].ToString() ?? "Sem faixa";

            pessoas.Add(pessoa);
        }
        CloseConexao();
        return pessoas;
    }


    public static void Criar(Pessoa pessoa)
    {
        InitConexao();
        string query = $"INSERT INTO aluno (nome, idade, grau, faixa) VALUES ('{pessoa.Nome}', {pessoa.Idade} , {pessoa.Grau}, '{pessoa.Faixa}')";
        MySqlCommand command = new MySqlCommand(query, conexao);
        command.ExecuteNonQuery();
        pessoas.Add(pessoa);
        CloseConexao();
    }
    public static List<Pessoa> Listar()
    {
        return pessoas;
    }
    public static void Alterar(int index, string nome, int idade)
    {
        InitConexao();
        string query = $"UPDATE aluno SET nome = '{nome}', idade = {idade} WHERE id = {pessoas[index].Id}";
        MySqlCommand command = new MySqlCommand(query, conexao);
        command.ExecuteNonQuery();
        pessoas[index].Nome = nome;
        pessoas[index].Idade = idade;
        CloseConexao();
    }
    public static void AlterarGraduacao(int index, int grau, string faixa)
    {
        InitConexao();
        string query = $"UPDATE aluno SET grau = {grau}, faixa = '{faixa}' WHERE id = {pessoas[0].Id}";
        MySqlCommand command = new MySqlCommand(query, conexao);
        command.ExecuteNonQuery();
        pessoas[index].Grau = grau;
        pessoas[index].Faixa = faixa;
        CloseConexao();
    }
    public static void Deletar(int index)
    {
        InitConexao();
        string query = $"DELETE FROM aluno WHERE id = {pessoas[index].Id}";
        MySqlCommand command = new MySqlCommand(query, conexao);
        command.ExecuteNonQuery();
        pessoas.RemoveAt(index);
    }
}