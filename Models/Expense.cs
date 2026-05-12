namespace ExpenceAPI.Models
{
    public class Expense
    {
        public int Id { get; set; }
        public ExpenseCategory Category { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public DateTime ExpenseDate { get; set; }
    }
    public enum ExpenseCategory
    {
        Curries,
        Veg,
        NonVeg,
        MilkCurd,
        Vegetables,
        Medicines,
        Groceries,
        Tiffins,
        Travel,
        Water,
        Oil,
        Petrol,
        Snacks,
        Clothes,
        Other
    }

}
