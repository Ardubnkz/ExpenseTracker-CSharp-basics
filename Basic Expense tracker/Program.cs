namespace Basic_Expense_tracker
{
    internal class Program
    {
        #region INTERFACE
        interface IExpenseRepository
        {
            void Add(Expense expense);
            List<Expense> GetAll();
            decimal GetTotal();
            List<Expense> GetByCategory(string category);
        }
        #endregion
        #region CLASSES
        abstract class Expense
        {
            public string Title { get; set; }
            public decimal Amount { get; set; }
            public DateTime Date { get; set; }
            public Expense(string title, decimal amount, DateTime date)
            {
                Title = title;
                Amount = amount;
                Date = date;
            }
            public abstract string GetCategory();
            public override string ToString()
            {
                return $"{Title} - {Amount:C} on {Date.ToShortDateString()} ({GetCategory()})";
            }
        }
        class  FoodExpense : Expense
        {
         public FoodExpense(string title, decimal amount, DateTime date) : base(title, amount, date) { }
            public override string GetCategory()
            {
                return "Food";
            }
        }
        class TransportExpense : Expense
        {
            public TransportExpense(string title, decimal amount, DateTime date) : base(title, amount, date) { }
            public override string GetCategory()
            {
                return "Transport";
            }
        }
        #endregion
        #region REPOSITORY
        class ExpenseRepository : IExpenseRepository
        {
            private readonly List<Expense> _expenses = new();
            public void Add(Expense expense)
            {
                if (expense.Amount <= 0)
                    throw new ArgumentNullException(nameof(expense));
                _expenses.Add(expense);
            }
            public List<Expense> GetAll()
            {
                return _expenses;
            }
            public decimal GetTotal()
            {
                return _expenses.Sum(e => e.Amount);
            }
            public List<Expense> GetByCategory(string category)
            {
                return _expenses.Where(e => e.GetCategory().ToLower() == category.ToLower()).ToList();
            }
        }
        #endregion
        #region METHODS
        static void AddExpense(IExpenseRepository repo)
        {
            Console.WriteLine("Enter title: ");
            string title = Console.ReadLine();
            Console.WriteLine("Enter amount: ");
            decimal amount = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Enter category(food/transport): ");
            string category = Console.ReadLine();
            Expense expense = category.ToLower() switch
            {
                "food" => new FoodExpense(title, amount, DateTime.Now),
                "transport" => new TransportExpense(title, amount, DateTime.Now),
                _ => throw new ArgumentException("Invalid category")
            };
            repo.Add(expense);
            Console.WriteLine("Expense added successfully.");
        }
        static void ListExpenses(IExpenseRepository repo)
        {
            var expenses = repo.GetAll();
            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses recorded.");
                return;
            }
            foreach (var expense in expenses)
            {
                Console.WriteLine(expense);
            }
        }
        static void ListByCategory(IExpenseRepository repo)
        {
            Console.WriteLine("Enter a category(food/transport): ");
            string cat = Console.ReadLine();
            var expenses = repo.GetByCategory(cat);
            var filtered = repo.GetByCategory(cat);
            if (filtered.Count == 0)
            {
                Console.WriteLine($"No expenses recorded in category: {cat}");
                return;
            }
            foreach (var e in filtered)
            {
                Console.WriteLine(e);
            }
        }
        #endregion
        #region MAIN APP
        static void Main(string[] args)
            {
                IExpenseRepository repo = new ExpenseRepository();
            bool loop = true;
            while (loop)
            {
                Console.WriteLine("-----Expense Tracker------");
                Console.WriteLine("1. Add Expense");
                Console.WriteLine("2. List all expenses");
                Console.WriteLine("3. Filter by category");
                Console.WriteLine("4. Total Amount");
                Console.WriteLine("5. Exit");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddExpense(repo);
                        break;
                    case "2":
                        ListExpenses(repo);
                        break;
                    case "3":
                        ListByCategory(repo);
                        break;
                    case "4":
                        Console.WriteLine($"Total Expense Amount: {repo.GetTotal():C}");
                        break;
                    case "5":
                        loop = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }
        #endregion
    }
}

