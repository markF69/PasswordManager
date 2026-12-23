using PasswordManager.Data;
using PasswordManager.Model;

namespace PasswordManager.Service
{
    internal class ManagerAddService
    {
        public static List<Category> GetCategories()
        {
            using var db = new PasswordManagerDbContext();
            return db.CategoriesTable.ToList();
        }

        public static (bool Result, string Message) AddCategory(string name)
        {
            using var db = new PasswordManagerDbContext();

            if (!Helper.CategoryNotNull(name))
            {
                return (false, "Category name can't be empty");
            }

            if (!Helper.CategoryNameLengthCheck(name))
            {
                return (false, "Category name can't be longer than 32 characters");
            }

            string lowercaseName = name.Trim().ToLowerInvariant();
            char firstLetter = char.ToUpperInvariant(lowercaseName[0]);
            string categoryName = firstLetter + lowercaseName.Substring(1); // soCIaL > Social

            if (Helper.CategoryExistsCheck(categoryName, db))
            {
                return (false, "Category already exists");
            }

            var newCategory = new Category { Name = categoryName };

            db.Add(newCategory);
            db.SaveChanges();

            return (true, "Category added successfully");
        }
    }
}
