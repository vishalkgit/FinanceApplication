using FinanceApplication.Models;
using FinanceApplication.Service;
using Microsoft.AspNetCore.Mvc;

namespace FinanceApplication.Controllers
{
    public class CostController : Controller
    {

        private readonly ICostInterface _costInterface;

        public CostController(ICostInterface costInterface)
        {
            _costInterface = costInterface;
        }

        public IActionResult Index()
        {
            var res = _costInterface.getAll();
            return View(res);

        }

        public IActionResult Add(Cost cost)
        {
            if (ModelState.IsValid)
            {
                _costInterface.Add(cost);

                return RedirectToAction("Index", "Cost");


            }
            return View(cost);

        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            var res = _costInterface.FindById(id);
            return View(res);
        }

        [HttpPost]
        public IActionResult Update(Cost cs)
        {
            var res = _costInterface.Update(cs);
            return RedirectToAction("Index", "Cost");

        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var res = _costInterface.FindById(id);
            return View(res);
        }

        [HttpPost]
        public IActionResult Delete(Cost cs)
        {
            var res = _costInterface.Delete(cs.Id);
            return RedirectToAction("Index", "Cost");
        }

    }
}
