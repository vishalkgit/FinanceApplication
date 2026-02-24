using FinanceApplication.Data;
using FinanceApplication.Models;
using FinanceApplication.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceApplication.Controllers
{
    public class ExpenseController : Controller
    {

        private readonly IExpenseService _expenseService;

        public ExpenseController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        public async Task<IActionResult> Index()
        {
            var res = await _expenseService.getAll();
            return View(res);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Expense exp)
        {
            if (ModelState.IsValid)
            {

                await _expenseService.Add(exp);

                return RedirectToAction("Index", "Expense");
            }
            return View(exp);
        }


        public IActionResult getChart()
        {
            var data = _expenseService.getChartData();
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var res = await _expenseService.FindById(id);
            return View(res);
        }

        [HttpPost]

        public async Task<IActionResult> Update(Expense exp)
        {
            if (ModelState.IsValid)
            {
                await _expenseService.Update(exp);

                return RedirectToAction("Index", "Expense");
            }
            return View(exp);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var res = await _expenseService.FindById(id);
            return View(res);
        }


        [HttpPost]
       // [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(Expense exp)
        {
            await _expenseService.Delete(exp.Eid);
            return RedirectToAction("Index", "Expense");
        }
    }
}
