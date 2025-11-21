namespace GestaoEscolarModelo.Models;

public partial class Nota
{
    public double Media()
    {
        List<double> notas = new List<double>() { Nota1, Nota2, Nota3 };
        int totalNotas = notas.Count;

        double total = notas.Sum() / totalNotas;

        return total;
    }
}
