using System.Globalization;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.EntityFrameworkCore;

public delegate int MathOperation(int a, int b);

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Grade { get; set; }
}

public class SchoolContext : DbContext
{
    public DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseInMemoryDatabase("quiz3");
    }
    
}

public class Program
{

    static int AddMethods(int a, int b)
    {
        return a + b;
    }

    public static void Main(string[] args)
    {
        //Task1
        List<int> numbers = new List<int> { 5, 8, 12, 3 };

        numbers.Add(20);
        Console.WriteLine("elementebi:");
        foreach (int i in numbers)
        {
            Console.Write(i + " ");
        }

        Console.WriteLine();

        int targetNumber = 12;
        int index = numbers.IndexOf(targetNumber);
        Console.WriteLine($"index of 12: {index}");

        numbers.Remove(12);

        foreach (int num in numbers)
        {
            Console.WriteLine(num + " ");
        }

        //task2
        MathOperation traditionalAdd = AddMethods;
        Console.WriteLine($"tradiciuli: {traditionalAdd(5, 10)}");
        MathOperation multiplyOp = delegate(int a, int b) { return a * b; };

        MathOperation addOp = (a, b) => a + b;

        Console.WriteLine($"gamravleba: {multiplyOp(5, 10)}");
        Console.WriteLine($"lambda: {addOp(5, 20)}");
        ;
        Console.WriteLine();

        //Task3
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        using (var db = new SchoolContext())
        {
            bool running = true;
            while (running)
            {
                try
                {
                    Console.WriteLine("აირჩიეთ ოპერაცია:");
                    Console.WriteLine("1. სტუდენტის დამატება (Create)");
                    Console.WriteLine("2. სტუდენტების ნახვა (Read)");
                    Console.WriteLine("3. ნიშნის/კლასის განახლება (Update)");
                    Console.WriteLine("4. სტუდენტის წაშლა (Delete)");
                    Console.WriteLine("5. გამოსვლა");
                    Console.Write("თქვენი არჩევანი: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("შეიყვანეთ სახელი: ");
                            string name = Console.ReadLine();
                            Console.Write("sheiyvanet nishani: ");
                            int grade = int.Parse(Console.ReadLine());

                            Student newStudent = new Student { Name = name, Grade = grade };

                            db.Students.Add(newStudent);
                            db.SaveChanges();

                            Console.WriteLine("studenti daemata");

                            break;

                        case "2":
                            var students = db.Students.ToList();
                            Console.WriteLine("studentebi:");
                            if (students.Count == 0)
                            {
                                Console.WriteLine("carielia!");
                            }

                            foreach (var s in students)
                            {
                                Console.WriteLine($"ID: {s.Id}, Name: {s.Name}, Grade: {s.Grade}");
                            }

                            break;

                        case "3":
                            Console.WriteLine("sheiyvanet im studentis id romelic gindat rom ganaaxlot");
                            int updateId = int.Parse(Console.ReadLine());

                            var studentToUpdate = db.Students.Find(updateId);
                            if (studentToUpdate != null)
                            {
                                Console.WriteLine("sheiyvanet axali grade");
                                studentToUpdate.Grade = int.Parse(Console.ReadLine());
                                db.SaveChanges();
                                Console.WriteLine("ganaxlda");
                            }
                            else
                            {
                                Console.WriteLine("am id it studenti ver moidzebna");
                            }

                            break;

                        case "4":
                            Console.WriteLine("sheiyvanet studentis id");

                            int deleteId = int.Parse(Console.ReadLine());

                            var studentToDelete = db.Students.Find(deleteId);

                            if (studentToDelete != null)
                            {
                                db.Students.Remove(studentToDelete);
                                db.SaveChanges();
                                Console.WriteLine("studenti waishala");
                            }
                            else
                            {
                                Console.WriteLine("studenti am id it ver moidzebna");
                            }

                            break;

                        case "5":
                            running = false;
                            break;

                        default:
                            Console.WriteLine("araswori archevani scadet tavidan");
                            break;


                    }
                }

                catch (Exception ex)
                {
                    Console.WriteLine($"moxda shecdoma: {ex.Message}");
                }
            }

        }

    }
}