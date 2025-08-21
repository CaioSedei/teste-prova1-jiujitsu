
using Controller;
using Model;

namespace teste_prova1;


public class ViewPessoa : Form
{
    //labelNome labelIdade
    //inputNome inputIdade
    private readonly Label LblNome;
    private readonly TextBox InpNome;
    private readonly Label LblIdade;
    private readonly TextBox InpIdade;
    private readonly Label LblFaixa;
    private readonly TextBox InpFaixa;
    private readonly Label LblGrau;
    private readonly TextBox InpGrau;
    private readonly Button BntCadastrar;
    private readonly Button BntAlterar;
    private readonly Button BntAlterarGraduacao;
    private readonly Button BntDeletar;
    private readonly DataGridView DgvPessoas;


    public ViewPessoa()
    {
        ControllerPessoa.Sicronizar();

        Size = new Size(600,600 );
        StartPosition = FormStartPosition.CenterScreen;



        LblNome = new Label
        {
            Text = "Nome",
            Location = new Point(50, 50)
        };

        InpNome = new TextBox
        {
            Name = "Nome",
            Size = new Size(200, 20),
            Location = new Point(150, 50)
        };



        LblIdade = new Label
        {
            Text = "Idade",
            Location = new Point(50, 100)
        };

        InpIdade = new TextBox
        {
            Name = "Idade",
            Size = new Size(200, 20),
            Location = new Point(150, 100)
        };

        LblFaixa = new Label
        {
            Text = "Faixa",
            Location = new Point(50, 150)
        };

        InpFaixa = new TextBox
        {
            Name = "Faixa",
            Size = new Size(200, 20),
            Location = new Point(150, 150)
        };

        LblGrau = new Label
        {
            Text = "Grau",
            Location = new Point(50, 200)
        };

        InpGrau = new TextBox
        {
            Name = "Grau",
            Size = new Size(200, 20),
            Location = new Point(150, 200)
        };



        BntCadastrar = new Button
        {
            Text = "Cadastrar",
            Location = new Point(50, 250)
            // Location = new Point(50, 150)
        };
        BntCadastrar.Click += Criar;



        BntAlterar = new Button
        {
            Text = "Alterar",
            Location = new Point(150, 250)
            // Location = new Point(150, 150)
        };
        BntAlterar.Click += Alterar;

        BntAlterarGraduacao = new Button
        {
            Text = "Alterar Graduação",
            Location = new Point(250, 250)
        };
        BntAlterarGraduacao.Click += AlterarGraduacao;


        BntDeletar = new Button
        {
            Text = "Deletar",
            Location = new Point(350, 250)
            // Location = new Point(250, 150)
        };
        BntDeletar.Click += Deletar;



        DgvPessoas = new DataGridView
        {
            Location = new Point(0, 300),
            Size = new Size(600, 300)
            // Location = new Point(0, 200),
            // Size = new Size(400, 150)
        };

        Controls.Add(LblNome);
        Controls.Add(LblIdade);
        Controls.Add(InpIdade);
        Controls.Add(InpNome);
        Controls.Add(LblFaixa);
        Controls.Add(InpFaixa);
        Controls.Add(LblGrau);
        Controls.Add(InpGrau);

        Controls.Add(BntAlterar);
        Controls.Add(BntAlterarGraduacao);
        Controls.Add(BntCadastrar);
        Controls.Add(BntDeletar);
        Controls.Add(DgvPessoas);

        Listar();
    }


    private void Listar()
    {
        List<Pessoa> pessoas = ControllerPessoa.Listar();
        DgvPessoas.DataSource = pessoas;
        DgvPessoas.AutoGenerateColumns = false;
        DgvPessoas.Columns.Clear();
        DgvPessoas.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Nome",
            HeaderText = "Nome",

        });
        DgvPessoas.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Idade",
            HeaderText = "Idade"
        });
        DgvPessoas.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Faixa",
            HeaderText = "Faixa"
        });
        DgvPessoas.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Grau",
            HeaderText = "Grau"
        });

    }



    private void Criar(object? sender, EventArgs e)
    {
        if (InpNome.Text.Length < 1)
        {
            MessageBox.Show("Favor preencher o campo nome");
            return;
        }
        else if (InpIdade.Text.Length < 1)
        {
            MessageBox.Show("Favor preencher o campo idade");
            return;
        }
        else if (InpFaixa.Text.Length < 1)
        {
            MessageBox.Show("Favor preencher o campo faixa");
            return;
        }
        else if (InpGrau.Text.Length < 1)
        {
            MessageBox.Show("Favor preencher o campo grau");
            return;
        }

        ControllerPessoa.Criar(InpNome.Text, Convert.ToInt32(InpIdade.Text), Convert.ToInt32(InpGrau.Text), InpFaixa.Text);
        //chamar o controller
        MessageBox.Show("Pessoa cadastrada com sucesso");
        //recarregar a listagem
        Listar();
    }

    private void Alterar(object? sender, EventArgs e)
    {
        int index = DgvPessoas.SelectedRows[0].Index;

        if (InpNome.Text.Length < 1)
        {
            MessageBox.Show("Favor preencher o campo nome");
            return;
        }
        else if (InpIdade.Text.Length < 1)
        {
            MessageBox.Show("Favor preencher o campo idade");
            return;
        }

        ControllerPessoa.Alterar(index, InpNome.Text, Convert.ToInt32(InpIdade.Text));
        MessageBox.Show("Pessoa cadastrada com sucesso");

        Listar();

    }

    private void AlterarGraduacao(object? sender, EventArgs e)
    {
        int index = DgvPessoas.SelectedRows[0].Index;

        if (InpGrau.Text.Length < 1)
        {
            MessageBox.Show("Favor preencher o campo grau");
            return;
        }
        else if (InpFaixa.Text.Length < 1)
        {
            MessageBox.Show("Favor preencher o campo faixa");
            return;
        }

        ControllerPessoa.AlterarGraduacao(index, Convert.ToInt32(InpGrau.Text), InpFaixa.Text);
        MessageBox.Show("Graduação alterada com sucesso");

        Listar();
    }



    private void Deletar(object? sender, EventArgs e)
    {
        int index = DgvPessoas.SelectedRows[0].Index;
        ControllerPessoa.Deletar(index);
        Listar();
    }

}
