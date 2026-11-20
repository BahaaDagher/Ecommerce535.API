using Microsoft.EntityFrameworkCore;

namespace Ecommerce535.API.Repositories
{
    public interface IProductSubImageRepository : IRepository<ProductSubImage>
    { 
        void RemoveRange(IEnumerable<ProductSubImage> productSubImages);
    }
}
