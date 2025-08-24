using BudgetPlannerApp.Consts;
using BudgetPlannerApp.Model;
using BudgetPlannerApp.Repository.Interface;
using System.Data.Entity;

public class ItemRepository : IItemRepository
{
    public bool AddNewItem(Item todoItem)
    {
        using (var db = new BudgetPlannerAppContext())
        {
            todoItem.UserId = SessionInfo.UserId;
            db.Items.Add(todoItem);
            return db.SaveChanges() > 0;
        }
    }

    public List<Item> GetItems(int userId, int todoId)
    {
        using (var db = new BudgetPlannerAppContext())
        {
            return db.Items.Where(p => p.UserId == userId && p.ToDoListId == todoId).ToList();
        }
    }

    public List<Item> GetAllItems()
    {
        using (var db = new BudgetPlannerAppContext())
        {
            return db.Items.ToList();
        }
    }

    public bool DeleteItem(Item item)
    {
        using (var db = new BudgetPlannerAppContext())
        {
            db.Items.Attach(item);
            db.Entry(item).State = EntityState.Deleted;
            return db.SaveChanges() > 0;
        }
    }

    public bool UpdateItemPrice(int itemId, decimal newPrice)
    {
        using (var db = new BudgetPlannerAppContext())
        {
            var item = db.Items.FirstOrDefault(p => p.Id == itemId);
            if (item != null)
            {
                item.Price = newPrice;
                db.Items.Attach(item);
                db.Entry(item).State = EntityState.Modified;
                return db.SaveChanges() > 0;
            }
            return false; // Item not found
        }
    }

    public List<Item> FilterItems(string searchText, string selectedItem, DateTime date)
    {
        using (var db = new BudgetPlannerAppContext())
        {
            return selectedItem == "All"
                ? db.Items.Where(p => p.Name.Contains(searchText) && p.BuyDate <= date).ToList()
                : db.Items.ToList();
        }
    }

    public bool UpdateItem(Item item)
    {
        try
        {
            using (var db = new BudgetPlannerAppContext())
            {
                var existingItem = db.Items.FirstOrDefault(i => i.Id == item.Id);
                if (existingItem != null)
                {
                    existingItem.Name = item.Name;
                    existingItem.Description = item.Description;
                    existingItem.Price = item.Price;
                    existingItem.BuyDate = item.BuyDate;
                    db.SaveChanges();
                    return true;
                }
                return false; // Item not found
            }
        }
        catch
        {
            return false;
        }
    }

    public decimal GetTotalExpense(int userId)
    {
        using (var db = new BudgetPlannerAppContext())
        {
            return db.Items.Where(p => p.UserId == userId).Sum(item => (decimal?)item.Price) ?? 0;
        }
    }

    public decimal GetTotalExpenseByDate(int userId, DateTime startDate, DateTime endDate)
    {
        using (var db = new BudgetPlannerAppContext())
        {
            return db.Items
                .Where(p => p.UserId == userId && p.BuyDate >= startDate && p.BuyDate <= endDate)
                .Sum(p => (decimal?)p.Price) ?? 0;
        }
    }

    public decimal GetTotalExpenseByCategoryId(int userId, int todoId)
    {
        using (var db = new BudgetPlannerAppContext())
        {
            return db.Items
                .Where(p => p.UserId == userId && p.ToDoListId == todoId)
                .Sum(p => (decimal?)p.Price) ?? 0;
        }
    }

    public decimal GetTotalExpenseByCategoryIdAndDate(int userId, int categoryId, DateTime startDate, DateTime endDate)
    {
        using (var db = new BudgetPlannerAppContext())
        {
            return db.Items
                .Where(item => item.UserId == userId && item.ToDoListId == categoryId && item.BuyDate >= startDate && item.BuyDate <= endDate)
                .Sum(item => (decimal?)item.Price) ?? 0;
        }
    }

    public IEnumerable<Item?> GetItems(int id)
    {
        throw new NotImplementedException();
    }
}