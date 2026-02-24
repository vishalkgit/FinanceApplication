using FinanceApplication.Models;

namespace FinanceApplication.Service
{

    public interface ICostInterface
    {

        public IEnumerable<Cost> getAll();

        public Cost Add(Cost cost);

        public Cost Update(Cost cost);

        public Cost FindById(int id);

        public int Delete(int id);
    }
}
