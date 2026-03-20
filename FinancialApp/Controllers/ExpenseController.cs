using FinancialApp.Data;
using FinancialApp.Data.Service;
using FinancialApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinancialApp.Controllers
{
    public class ExpenseController : Controller
    {
        // GET: ExpenseController
        public IExpenseService _expenseService;


        public ExpenseController(IExpenseService service)
        {
            this._expenseService = service;
        }

        public async Task<ActionResult> Index()
        {
            
            var expenses = _expenseService.GetAll();
            
            return View(expenses);

        }

        public async Task<IActionResult> Create(Expense expense)
        {
            if(ModelState.IsValid)
            {
                await _expenseService.Add(expense);

                return RedirectToAction("Index");
            }

            return View(expense);
        }

    }
}
