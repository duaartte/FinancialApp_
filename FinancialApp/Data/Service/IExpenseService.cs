using System;
using FinancialApp.Models;

namespace FinancialApp.Data.Service;

public interface IExpenseService
{
    Task<IEnumerable<Expense>> GetAll();
    Task Add(Expense expense);

}
