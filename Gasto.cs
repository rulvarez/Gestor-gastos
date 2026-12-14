class Gasto
{
    public string Concepto { get; set; }
    public decimal Importe { get; set; }
    public string Categoria { get; set; }

    public Gasto(string concepto, decimal importe, string categoria)
    {
        Concepto = concepto;
        Importe = importe;
        Categoria = categoria;
    }
}