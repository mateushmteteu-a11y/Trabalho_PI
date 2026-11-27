using System;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace SistemaSustentabilidade
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcao;

            do
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine(" CONSUMO CONSCIENTE E SUSTENTABILIDADE");
                Console.WriteLine("====================================");
                Console.WriteLine("1 - Cadastrar");
                Console.WriteLine("2 - Consultar");
                Console.WriteLine("3 - Atualizar");
                Console.WriteLine("4 - Excluir");
                Console.WriteLine("5 - Sair");
                Console.WriteLine("====================================");

                opcao = LerInteiro("Escolha uma opção: ");

                switch (opcao)
                {
                    case 1:
                        Cadastro();
                        break;

                    case 2:
                        Consulta();
                        break;

                    case 3:
                        Atualizacao();
                        break;

                    case 4:
                        Exclusao();
                        break;

                    case 5:
                        Console.WriteLine("Sistema encerrado!");
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        Pausar();
                        break;
                }

            } while (opcao != 5);
        }

        // CADASTRO
        static void Cadastro()
        {
            Console.Clear();
            Console.WriteLine("===== CADASTRO =====");
            Console.WriteLine("1 - Usuário");
            Console.WriteLine("2 - Produto");
            Console.WriteLine("3 - Consumo");
            Console.WriteLine("4 - Ação sustentável");

            int opcao = LerInteiro("Escolha: ");

            switch (opcao)
            {
                case 1:
                    string nome = LerTexto("Nome: ");
                    string email = LerTexto("Email: ");
                    string telefone = LerTexto("Telefone: ");

                    Executar(
                        "INSERT INTO Usuario (nome, email, telefone) VALUES (@nome, @email, @telefone)",
                        new MySqlParameter("@nome", nome),
                        new MySqlParameter("@email", email),
                        new MySqlParameter("@telefone", telefone)
                    );
                    break;

                case 2:
                    string nomeProduto = LerTexto("Nome do produto: ");
                    string categoria = LerTexto("Categoria: ");
                    string tipo = LerTexto("Tipo: ");

                    Executar(
                        "INSERT INTO Produto (nome, categoria, tipo) VALUES (@nome, @categoria, @tipo)",
                        new MySqlParameter("@nome", nomeProduto),
                        new MySqlParameter("@categoria", categoria),
                        new MySqlParameter("@tipo", tipo)
                    );
                    break;

                case 3:
                    decimal quantidade = LerDecimal("Quantidade: ");
                    DateTime dataConsumo = LerData("Data do consumo (dd/mm/aaaa): ");
                    int idUsuario = LerInteiro("ID do usuário: ");
                    int idProduto = LerInteiro("ID do produto: ");

                    Executar(
                        "INSERT INTO Consumo (quantidade, data_consumo, id_usuario, id_produto) VALUES (@quantidade, @data, @usuario, @produto)",
                        new MySqlParameter("@quantidade", quantidade),
                        new MySqlParameter("@data", dataConsumo),
                        new MySqlParameter("@usuario", idUsuario),
                        new MySqlParameter("@produto", idProduto)
                    );
                    break;

                case 4:
                    string descricao = LerTexto("Descrição da ação: ");
                    string categoriaAcao = LerTexto("Categoria: ");
                    DateTime dataAcao = LerData("Data da ação (dd/mm/aaaa): ");
                    int idUsuarioAcao = LerInteiro("ID do usuário: ");

                    Executar(
                        "INSERT INTO AcaoSustentavel (descricao, categoria, data_acao, id_usuario) VALUES (@descricao, @categoria, @data, @usuario)",
                        new MySqlParameter("@descricao", descricao),
                        new MySqlParameter("@categoria", categoriaAcao),
                        new MySqlParameter("@data", dataAcao),
                        new MySqlParameter("@usuario", idUsuarioAcao)
                    );
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            Pausar();
        }

        // CONSULTA
        static void Consulta()
        {
            Console.Clear();
            Console.WriteLine("===== CONSULTAS =====");
            Console.WriteLine("1 - Usuários");
            Console.WriteLine("2 - Produtos");
            Console.WriteLine("3 - Consumos");
            Console.WriteLine("4 - Ações sustentáveis");

            int opcao = LerInteiro("Escolha: ");

            switch (opcao)
            {
                case 1:
                    Consultar("SELECT * FROM Usuario");
                    break;

                case 2:
                    Consultar("SELECT * FROM Produto");
                    break;

                case 3:
                    Consultar(
                        @"SELECT Consumo.id_consumo, Consumo.quantidade,
                        Consumo.data_consumo, Usuario.nome AS usuario,
                        Produto.nome AS produto
                        FROM Consumo
                        INNER JOIN Usuario ON Consumo.id_usuario = Usuario.id_usuario
                        INNER JOIN Produto ON Consumo.id_produto = Produto.id_produto"
                    );
                    break;

                case 4:
                    Consultar(
                        @"SELECT AcaoSustentavel.id_acao,
                        AcaoSustentavel.descricao,
                        AcaoSustentavel.categoria,
                        AcaoSustentavel.data_acao,
                        Usuario.nome AS usuario
                        FROM AcaoSustentavel
                        INNER JOIN Usuario
                        ON AcaoSustentavel.id_usuario = Usuario.id_usuario"
                    );
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            Pausar();
        }

        // ATUALIZAÇÃO
        static void Atualizacao()
        {
            Console.Clear();
            Console.WriteLine("===== ATUALIZAÇÃO =====");
            Console.WriteLine("1 - Usuário");
            Console.WriteLine("2 - Produto");
            Console.WriteLine("3 - Consumo");
            Console.WriteLine("4 - Ação sustentável");

            int opcao = LerInteiro("Escolha: ");

            switch (opcao)
            {
                case 1:
                    int idUsuario = LerInteiro("ID do usuário: ");
                    string nome = LerTexto("Novo nome: ");
                    string email = LerTexto("Novo email: ");
                    string telefone = LerTexto("Novo telefone: ");

                    Executar(
                        "UPDATE Usuario SET nome=@nome, email=@email, telefone=@telefone WHERE id_usuario=@id",
                        new MySqlParameter("@nome", nome),
                        new MySqlParameter("@email", email),
                        new MySqlParameter("@telefone", telefone),
                        new MySqlParameter("@id", idUsuario)
                    );
                    break;

                case 2:
                    int idProduto = LerInteiro("ID do produto: ");
                    string nomeProduto = LerTexto("Novo nome: ");
                    string categoria = LerTexto("Nova categoria: ");
                    string tipo = LerTexto("Novo tipo: ");

                    Executar(
                        "UPDATE Produto SET nome=@nome, categoria=@categoria, tipo=@tipo WHERE id_produto=@id",
                        new MySqlParameter("@nome", nomeProduto),
                        new MySqlParameter("@categoria", categoria),
                        new MySqlParameter("@tipo", tipo),
                        new MySqlParameter("@id", idProduto)
                    );
                    break;

                case 3:
                    int idConsumo = LerInteiro("ID do consumo: ");
                    decimal quantidade = LerDecimal("Nova quantidade: ");
                    DateTime data = LerData("Nova data (dd/mm/aaaa): ");

                    Executar(
                        "UPDATE Consumo SET quantidade=@quantidade, data_consumo=@data WHERE id_consumo=@id",
                        new MySqlParameter("@quantidade", quantidade),
                        new MySqlParameter("@data", data),
                        new MySqlParameter("@id", idConsumo)
                    );
                    break;

                case 4:
                    int idAcao = LerInteiro("ID da ação: ");
                    string descricao = LerTexto("Nova descrição: ");
                    string categoriaAcao = LerTexto("Nova categoria: ");
                    DateTime dataAcao = LerData("Nova data (dd/mm/aaaa): ");

                    Executar(
                        "UPDATE AcaoSustentavel SET descricao=@descricao, categoria=@categoria, data_acao=@data WHERE id_acao=@id",
                        new MySqlParameter("@descricao", descricao),
                        new MySqlParameter("@categoria", categoriaAcao),
                        new MySqlParameter("@data", dataAcao),
                        new MySqlParameter("@id", idAcao)
                    );
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            Pausar();
        }

        // EXCLUSÃO
        static void Exclusao()
        {
            Console.Clear();
            Console.WriteLine("===== EXCLUSÃO =====");
            Console.WriteLine("1 - Usuário");
            Console.WriteLine("2 - Produto");
            Console.WriteLine("3 - Consumo");
            Console.WriteLine("4 - Ação sustentável");

            int opcao = LerInteiro("Escolha: ");

            switch (opcao)
            {
                case 1:
                    int idUsuario = LerInteiro("ID do usuário: ");
                    Executar(
                        "DELETE FROM Usuario WHERE id_usuario=@id",
                        new MySqlParameter("@id", idUsuario)
                    );
                    break;

                case 2:
                    int idProduto = LerInteiro("ID do produto: ");
                    Executar(
                        "DELETE FROM Produto WHERE id_produto=@id",
                        new MySqlParameter("@id", idProduto)
                    );
                    break;

                case 3:
                    int idConsumo = LerInteiro("ID do consumo: ");
                    Executar(
                        "DELETE FROM Consumo WHERE id_consumo=@id",
                        new MySqlParameter("@id", idConsumo)
                    );
                    break;

                case 4:
                    int idAcao = LerInteiro("ID da ação: ");
                    Executar(
                        "DELETE FROM AcaoSustentavel WHERE id_acao=@id",
                        new MySqlParameter("@id", idAcao)
                    );
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            Pausar();
        }

        // EXECUTAR COMANDOS NO BANCO
        static void Executar(string sql, params MySqlParameter[] parametros)
        {
            try
            {
                using (MySqlConnection conexao = Conexao.Conectar())
                {
                    conexao.Open();

                    using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                    {
                        comando.Parameters.AddRange(parametros);

                        int resultado = comando.ExecuteNonQuery();

                        if (resultado > 0)
                            Console.WriteLine("Operação realizada com sucesso!");
                        else
                            Console.WriteLine("Nenhum registro foi encontrado ou alterado.");
                    }
                }
            }
            catch (Exception erro)
            {
                Console.WriteLine("Erro: " + erro.Message);
            }
        }

        // CONSULTAR DADOS
        static void Consultar(string sql)
        {
            try
            {
                using (MySqlConnection conexao = Conexao.Conectar())
                {
                    conexao.Open();

                    using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                    using (MySqlDataReader leitor = comando.ExecuteReader())
                    {
                        if (!leitor.HasRows)
                        {
                            Console.WriteLine("Nenhum registro encontrado.");
                            return;
                        }

                        while (leitor.Read())
                        {
                            for (int i = 0; i < leitor.FieldCount; i++)
                            {
                                Console.Write(leitor.GetName(i) + ": ");
                                Console.Write(leitor.IsDBNull(i) ? "N/A" : leitor.GetValue(i));
                                Console.Write(" | ");
                            }

                            Console.WriteLine();
                        }
                    }
                }
            }
            catch (Exception erro)
            {
                Console.WriteLine("Erro: " + erro.Message);
            }
        }

        // LER TEXTO
        static string LerTexto(string mensagem)
        {
            Console.Write(mensagem);
            return Console.ReadLine() ?? "";
        }

        // LER NÚMERO INTEIRO
        static int LerInteiro(string mensagem)
        {
            int valor;

            while (true)
            {
                Console.Write(mensagem);
                string entrada = Console.ReadLine() ?? "";

                if (int.TryParse(entrada, out valor))
                    return valor;

                Console.WriteLine("Digite um número inteiro válido!");
            }
        }

        // LER NÚMERO DECIMAL
        static decimal LerDecimal(string mensagem)
        {
            decimal valor;

            while (true)
            {
                Console.Write(mensagem);
                string entrada = Console.ReadLine() ?? "";

                if (decimal.TryParse(entrada, NumberStyles.Number,
                    CultureInfo.CurrentCulture, out valor))
                    return valor;

                if (decimal.TryParse(entrada, NumberStyles.Number,
                    CultureInfo.InvariantCulture, out valor))
                    return valor;

                Console.WriteLine("Digite um número válido!");
            }
        }

        // LER DATA
        static DateTime LerData(string mensagem)
        {
            DateTime data;

            while (true)
            {
                Console.Write(mensagem);
                string entrada = Console.ReadLine() ?? "";

                if (DateTime.TryParse(entrada, out data))
                    return data.Date;

                Console.WriteLine("Digite uma data válida!");
            }
        }

        // PAUSAR TELA
        static void Pausar()
        {
            Console.WriteLine();
            Console.WriteLine("Pressione ENTER para continuar...");
            Console.ReadLine();
        }
    }
}