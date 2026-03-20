using System;
using FinancialApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancialApp.Data.Service;

public class ExpenseService : IExpenseService
{
    public readonly FinanceAppContext _context;
    public ExpenseService(FinanceAppContext context)
    {
        _context = context;
    }
    public async Task Add(Expense expense)
    {
        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Expense>> GetAll()
    {
       var expenses = await _context.Expenses.ToListAsync();
        return expenses;
    }
}
