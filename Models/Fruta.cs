namespace FrutasApi.Models;

public class Frutas
{
    public int Id { get; set; }
    public string Fruta { get; set; }
    public double Valor { get; set; }
    public DateTime DataVencimento { get; set; }

    public string Descricao { get; set; }
    
    public string Status { get; set; }

    public object? FirstOrDefault(Func<object, bool> func)
    {
        throw new NotImplementedException();
    }
}