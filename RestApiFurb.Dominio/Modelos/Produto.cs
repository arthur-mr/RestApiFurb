using RestApiFurb.Dominio.Modelos.Base;

namespace RestApiFurb.Dominio.Modelos;

public class Produto : ModeloComExclusao
{
    public string Nome { get; set; }
    public decimal Preco { get; set; }

    public Produto()
    { }

    public Produto(string nome, decimal preco)
    {
        Nome = nome;
        Preco = preco;
    }
}