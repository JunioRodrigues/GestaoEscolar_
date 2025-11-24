using GestaoEscolarContext.DataLayer.IRepository;
using Microsoft.EntityFrameworkCore;

namespace GestaoEscolarContext.DataLayer.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly EscolaContext _context;
        private readonly DbSet<T> _dbset;

        public Repository(EscolaContext ctx)
        {
            _context= ctx;
            _dbset= _context.Set<T>();
        }

        public int Count => _dbset.Count();

        public IEnumerable<T> List(QueryOptions<T> options)
        {
            return BuildQuery(options).ToList();
        }

        private IQueryable<T> BuildQuery(QueryOptions<T> options)
        {
            IQueryable<T> query = _dbset;
            if (options.HasOrderBy)
            {
                if (options.OrderByDirection == "asc")
                {
                    query = query.OrderBy(options.OrderBy);
                }
                else
                {
                    query = query.OrderByDescending(options.OrderBy);
                }
            }
            return query;
        }
    }
}
