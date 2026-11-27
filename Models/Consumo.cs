using System;

namespace SistemaSustentabilidade.Models
{
    public class Consumo
    {
        private int id;
        private decimal quantidade;
        private DateTime dataConsumo;
        private int idUsuario;
        private int idProduto;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public decimal Quantidade
        {
            get { return quantidade; }
            set { quantidade = value; }
        }

        public DateTime DataConsumo
        {
            get { return dataConsumo; }
            set { dataConsumo = value; }
        }

        public int IdUsuario
        {
            get { return idUsuario; }
            set { idUsuario = value; }
        }

        public int IdProduto
        {
            get { return idProduto; }
            set { idProduto = value; }
        }

        public Consumo(decimal quantidade, DateTime dataConsumo,
            int idUsuario, int idProduto)
        {
            Quantidade = quantidade;
            DataConsumo = dataConsumo;
            IdUsuario = idUsuario;
            IdProduto = idProduto;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Quantidade: {Quantidade} | Data: {DataConsumo:d}";
        }
    }
}