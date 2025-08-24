using System.Linq;
using BudgetPlannerApp.Model;
using BudgetPlannerApp.Repository.Interface;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace BudgetPlannerApp.Repository
{
    public class UserRepository : IUserRepository
    {

        private readonly BudgetPlannerAppContext _context;

        internal UserRepository(BudgetPlannerAppContext context)
        {
            _context = context;
        }

        public UserRepository()
        {
        }

        public User CheckLogin(string username, string password)
        {
            using (var db = new BudgetPlannerAppContext())
            {
                var result = db.Users.FirstOrDefault(p => p.UserName == username && p.Password == password);
                return result;
            }
        }

        public bool RegisterUser(string username, string password)
        {
            using (var db = new BudgetPlannerAppContext())
            {
                var user = new User
                {
                    UserName = username,
                    Password = password
                };
                db.Users.Add(user);
                var result = db.SaveChanges();
                return result > 0;
            }
        }

        public bool IsUserExist(string username)
        {
            try
            {
                return _context.Users.Any(u => u.UserName == username);
            }
            catch (InvalidOperationException ex)
            {
                // Логика обработки исключения
                Console.WriteLine("Ошибка: " + ex.Message);
                // Здесь можно вызвать метод для обновления базы данных
              
                return false;
            }
        }

      
    }
}