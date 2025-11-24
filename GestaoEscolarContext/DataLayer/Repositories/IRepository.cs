namespace GestaoEscolarContext.DataLayer.IRepository
{
    public interface IRepository<T> where T : class
    {
        public int Count { get; }
        IEnumerable<T> List(QueryOptions<T> options);
    }
}