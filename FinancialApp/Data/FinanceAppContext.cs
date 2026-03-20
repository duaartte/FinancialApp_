using System;
using FinancialApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancialApp.Data;

public class FinanceAppContext: DbContext
{
    public  FinanceAppContext(DbContextOptions<FinanceAppContext> options): base(options) {}
    public DbSet<Expense> Expenses { get; set; }
}
