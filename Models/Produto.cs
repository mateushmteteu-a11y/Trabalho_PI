namespace SistemaSustentabilidade.Models
{
    public class Produto
    {
        private int id;
        private string nome;
        private string categoria;
        private string tipo;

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

        public string Categoria
        {
            get { return categoria; }
            set { categoria = value; }
        }

        public string Tipo
        {
            get { return tipo; }
            set { tipo = value; }
        }

        public Produto(string nome, string categoria, string tipo)
        {
            Nome = nome;
            Categoria = categoria;
            Tipo = tipo;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Produto: {Nome} | Categoria: {Categoria}";
        }
    }
}