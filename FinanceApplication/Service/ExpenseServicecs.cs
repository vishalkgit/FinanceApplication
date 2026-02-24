using FinanceApplication.Data;
using FinanceApplication.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceApplication.Service
{
    public class ExpenseServicecs : IExpenseService
    {

        private readonly FinanceAppContext _appContext;

        public ExpenseServicecs(FinanceAppContext appContext)
        {
            _appContext = appContext;
        }

        public async Task Add(Expense expense)
        {
            await _appContext.Expenses.AddAsync(expense);
            _appContext.SaveChanges();
            
        }

        public async Task Delete(int id)
        {
            var res = _appContext.Expenses.Find(id);

            if(res!=null)
            {
                _appContext.Expenses.Remove(res);
                await _appContext.SaveChangesAsync();
            }

        }

        public async Task<Expense> FindById(int id)
        {
            var res= await _appContext.Expenses.FindAsync(id);
            return res;
        }

        public async Task<IEnumerable<Expense>> getAll()
        {
            var expense = await _appContext.Expenses.ToListAsync();
            return expense;
        }

        public IQueryable getChartData()
        {
            var data = _appContext.Expenses.GroupBy(e => e.Category)
                 .Select(g => new
                 {
                     Category = g.Key,
                     Total = g.Sum(e => e.Amount)
                 });
            return data;
        }

        public async Task Update(Expense expense)
        {
            _appContext.Expenses.Update(expense);
            _appContext.SaveChanges();
            
        }
    }
}
