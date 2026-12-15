using System;
class Gasto
{
    public string Concepto { get; set; }
    public decimal Importe { get; set; }
    public string Categoria { get; set; }
    public int Id { get; }
    public DateTime Fecha { get; }

    public Gasto(string concepto, decimal importe, string categoria, int id)
    {
        Concepto = concepto;
        Importe = importe;
        Categoria = categoria;
        Id = id;
        Fecha = DateTime.Now;
    }


    public override string ToString()
    {
        return $"[{Id}] {Fecha:d} - {Concepto} ({Categoria}): {Importe:C}";
    }
}