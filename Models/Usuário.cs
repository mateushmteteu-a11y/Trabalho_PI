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

        public Usuario(int id, string nome, string email, string telefone)
        {
            this.id = id;
            this.nome = nome;
            this.email = email;
            this.telefone = telefone;
        }

        public override string ToString()
        {
            return $"ID: {id} | Nome: {nome} | Email: {email} | Telefone: {telefone}";
        }
    }
}