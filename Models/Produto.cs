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

        public Produto(int id, string nome, string categoria, string tipo)
        {
            this.id = id;
            this.nome = nome;
            this.categoria = categoria;
            this.tipo = tipo;
        }

        public override string ToString()
        {
            return $"ID: {id} | Nome: {nome} | Categoria: {categoria} | Tipo: {tipo}";
        }
    }
}