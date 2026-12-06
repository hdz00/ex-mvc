namespace teste.Data
{
    using teste.Models;

    public static class ServicosData
    {
        public static List<Servico> Servicos=new List<Servico>
        {
            new Servico
            {
                Id=1,
                Nome="xxx",
                Descricao="Lorem ipsum dolor sit amet consectetur adipiscing elit.",
                Preco=500
            },

            new Servico
            {
                Id=2,
                Nome="yyy",
                Descricao="Lorem ipsum dolor sit amet consectetur adipiscing elit.",
                Preco=200
            },

            new Servico
            {
                Id=3,
                Nome="zzz",
                Descricao="Lorem ipsum dolor sit amet consectetur adipiscing elit.",
                Preco=150
            },

            new Servico
            {
                Id=4,
                Nome="aaa",
                Descricao="Lorem ipsum dolor sit amet consectetur adipiscing elit.",
                Preco=100
            },

            new Servico
            {
                Id=5,
                Nome="bbb",
                Descricao="Lorem ipsum dolor sit amet consectetur adipiscing elit.",
                Preco=50
            }
        };

        public static int ProximoId=6;
    }
}