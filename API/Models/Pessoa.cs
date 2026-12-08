namespace API.Models;

public class Pessoa{

    public int Id { get; set; }
    public string? Nome { get; set; }
    public float Altura { get; set; }
    public float Peso { get; set; }
    public float IMC { get; set; }
    public string? Classificacao { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.Now;

}