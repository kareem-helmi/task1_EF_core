using EF_core_task1.Data;
using EF_core_task1.models;

class Program
{
    static void Main(string[] args)
    {
        using (var context = new AppDbContext())
        {
            // Create DB if not exists
            context.Database.EnsureCreated();

            // Insert new project
            var proj = new Project
            {
                Cost = 1500 // Name will be "OurProject" by default
            };

            context.Projects.Add(proj);
            context.SaveChanges();
        }

        Console.WriteLine(" Project added successfully");
    }
}
