using FinanceApplication.Models;

namespace FinanceApplication.Service
{
    public interface IExpenseService
    {

        Task<IEnumerable<Expense>> getAll();
        Task Add(Expense expense);

        IQueryable getChartData();

        Task Update(Expense expense);

        public Task<Expense> FindById(int id);

        public Task Delete(int id);
    }
}
