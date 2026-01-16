using Microsoft.AspNetCore.Mvc;
using ExpenseTracker.Data;
using ExpenseTracker.Models;

namespace ExpenseTracker.Controllers
{
    public class ExpensesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ExpensesController(ApplicationDbContext db)
        {
            _db = db;
        }

        // READ: List all expenses
        public IActionResult Index()
        {
            var expenseList = _db.Expenses.ToList();
            return View(expenseList);
        }

        // CREATE: Display form
        public IActionResult Create() => View();

        // CREATE: Save to DB
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Expense obj)
        {
            if (ModelState.IsValid)
            {
                _db.Expenses.Add(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        // DELETE: Remove from DB
        [HttpPost]
        public IActionResult Delete(int? id)
        {
            var obj = _db.Expenses.Find(id);
            if (obj == null) return NotFound();

            _db.Expenses.Remove(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}