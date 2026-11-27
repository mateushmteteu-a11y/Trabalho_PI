using System;
using MySql.Data.MySqlClient;

namespace SistemaSustentabilidade
{
    public class BancoDados
    {
        public static void Executar(string sql, params MySqlParameter[] parametros)
        {
            using (MySqlConnection conexao = Conexao.Conectar())
            {
                conexao.Open();

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddRange(parametros);
                    int resultado = comando.ExecuteNonQuery();

                    if (resultado > 0)
                        Console.WriteLine("Operacao realizada com sucesso!");
                    else
                        Console.WriteLine("Nenhum registro encontrado.");
                }
            }
        }

        public static void Consultar(string sql)
        {
            using (MySqlConnection conexao = Conexao.Conectar())
            {
                conexao.Open();

                using (MySqlCommand comando = new MySqlCommand(sql, conexao))
                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    bool encontrou = false;

                    while (leitor.Read())
                    {
                        encontrou = true;

                        for (int i = 0; i < leitor.FieldCount; i++)
                        {
                            Console.Write(leitor.GetName(i) + ": ");
                            Console.Write(leitor.IsDBNull(i)
                                ? "NULL"
                                : leitor.GetValue(i));

                            Console.Write(" | ");
                        }

                        Console.WriteLine();
                    }

                    if (!encontrou)
                        Console.WriteLine("Nenhum registro encontrado.");
                }
            }
        }
    }
}