
using System;

namespace SistemaSustentabilidade.Models
{
    public class AcaoSustentavel
    {
        private int id;
        private string descricao;
        private string categoria;
        private DateTime dataAcao;
        private int idUsuario;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Descricao
        {
            get { return descricao; }
            set { descricao = value; }
        }

        public string Categoria
        {
            get { return categoria; }
            set { categoria = value; }
        }

        public DateTime DataAcao
        {
            get { return dataAcao; }
            set { dataAcao = value; }
        }

        public int IdUsuario
        {
            get { return idUsuario; }
            set { idUsuario = value; }
        }

        public AcaoSustentavel(
            int id,
            string descricao,
            string categoria,
            DateTime dataAcao,
            int idUsuario)
        {
            this.id = id;
            this.descricao = descricao;
            this.categoria = categoria;
            this.dataAcao = dataAcao;
            this.idUsuario = idUsuario;
        }

        public override string ToString()
        {
            return $"ID: {id} | Descrição: {descricao} | Categoria: {categoria} | Data: {dataAcao:dd/MM/yyyy} | Usuário: {idUsuario}";
        }
    }
}
