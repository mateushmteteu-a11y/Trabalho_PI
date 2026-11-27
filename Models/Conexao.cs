using MySql.Data.MySqlClient;

namespace SistemaSustentabilidade
{
    public class Conexao
    {
        private static string conexao =
            "Server=localhost;Database=Sustentabilidade;Uid=root;Pwd=;";

        public static MySqlConnection Conectar()
        {
            return new MySqlConnection(conexao);
        }
    }
}