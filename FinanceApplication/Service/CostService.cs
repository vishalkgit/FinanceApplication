using FinanceApplication.Data;
using FinanceApplication.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FinanceApplication.Service
{
    



    public class CostService:ICostInterface
    {

        private readonly FinanceAppContext _context;

        public CostService(FinanceAppContext context)
        {
            _context = context;

        }

        public Cost Add(Cost cost)
        {
           _context.Costs.Add(cost);
            _context.SaveChanges();
            return cost;
        }

        public int Delete(int id)
        {
            var res = _context.Costs.Find(id);
            if(res!=null)
            {
                _context.Costs.Remove(res);
                _context.SaveChanges();
                return 1;
            }
            return -1;
        }

        public Cost FindById(int id)
        {
            var res = _context.Costs.Find(id);
            return res;
        }

        public IEnumerable<Cost> getAll()
        {
           var res = _context.Costs.ToList();
            return res;
        }

        public Cost Update(Cost cost)
        {
           _context.Costs.Update(cost);
            _context.SaveChanges();
            return cost;
        }
    }
}
