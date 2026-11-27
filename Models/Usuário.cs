namespace SistemaSustentabilidade.Models
{
    public class Usuario
    {
        private int id;
        private string nome;
        private string email;
        private string telefone;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string Telefone
        {
            get { return telefone; }
            set { telefone = value; }
        }

        public Usuario(string nome, string email, string telefone)
        {
            Nome = nome;
            Email = email;
            Telefone = telefone;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Nome: {Nome} | Email: {Email}";
        }
    }
}