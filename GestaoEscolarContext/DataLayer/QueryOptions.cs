using System.Linq.Expressions;

namespace GestaoEscolarContext.DataLayer
{
    // T - significa que é uma classe genérica
    public class QueryOptions<T>
    {
        // <Func<T, Object>> - é um delegate que representa uma função que recebe um parâmetro do tipo T e retorna um objeto do tipo Object
        // Expression - representa uma árvore de expressão, que pode ser usada para construir consultas dinâmicas
        public Expression<Func<T, Object>> OrderBy { get; set; }=null!;

        // por padrão, a ordenação é ascendente
        public string OrderByDirection { get; set; } = "asc";

        // readonly - significa que a propriedade só pode ser lida, não pode ser modificada
        public bool HasOrderBy => OrderBy!= null;
    }
}
