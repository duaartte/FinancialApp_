using System;
using System.ComponentModel.DataAnnotations;

namespace FinancialApp.Models;

public class Expense
{
    public int Id { get; set; }
    public required string Description { get; set; }

    [Range(0.01, double.MaxValue)]
    public double Amount { get; set; }  
    public required string Category { get; set; }    
    public DateTime Date { get; set; } = DateTime.Now;
}
