using Microsoft.EntityFrameworkCore;

namespace Ecommerce535.API.Repositories
{
    public interface IProductColorRepository : IRepository<ProductColor>
    {
        void RemoveRange(IEnumerable<ProductColor> productColors);
    }
}
