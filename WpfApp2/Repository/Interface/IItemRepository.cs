using System;
using System.Collections.Generic;
using BudgetPlannerApp.Model;

namespace BudgetPlannerApp.Repository.Interface
{
    internal interface IItemRepository
    {
        bool AddNewItem(Item todoItem);

        List<Item> GetItems(int userId,int todoId);

        List<Item> GetAllItems();

        bool DeleteItem(Item item);

        bool UpdateItemPrice(int itemId, decimal newPrice);

        List<Item> FilterItems(string searchText, string selectedItem, DateTime date);

        bool UpdateItem(Item item);

        decimal GetTotalExpense(int UserId);

        decimal GetTotalExpenseByDate(int userId, DateTime startDate, DateTime endDate);

        decimal GetTotalExpenseByCategoryId(int userId, int todoId);

        decimal GetTotalExpenseByCategoryIdAndDate(int userId, int categoryId, DateTime startDate, DateTime endDate);
        IEnumerable<Item?> GetItems(int id);
    }
}