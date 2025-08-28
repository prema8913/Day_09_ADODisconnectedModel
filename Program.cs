using System;
using System.Data;

namespace ADODisconnectedDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            StudentUtility util = new StudentUtility();
            int choice;

            do
            {
                Console.WriteLine("\n=== Student CRUD Menu ===");
                Console.WriteLine("1. Display All Students");
                Console.WriteLine("2. Add Student");
                Console.WriteLine("3. Update Student");
                Console.WriteLine("4. Delete Student");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input. Try again.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\nAll Students:");
                        Display(util.GetAllStudents());
                        break;

                    case 2:
                        Console.Write("Enter Student ID: ");
                        int id = int.Parse(Console.ReadLine());
                        Console.Write("Enter Student Name: ");
                        string name = Console.ReadLine();
                        Console.Write("Enter Marks: ");
                        int marks = int.Parse(Console.ReadLine());

                        util.AddStudent(new Student { StuID = id, StutName = name, Marks = marks });
                        util.SaveChanges();
                        Console.WriteLine("Student Added Successfully!");
                        break;

                    case 3:
                        Console.Write("Enter Student ID to Update: ");
                        int uid = int.Parse(Console.ReadLine());
                        Console.Write("Enter New Name: ");
                        string uname = Console.ReadLine();
                        Console.Write("Enter New Marks: ");
                        int umarks = int.Parse(Console.ReadLine());

                        util.UpdateStudent(new Student { StuID = uid, StutName = uname, Marks = umarks });
                        util.SaveChanges();
                        Console.WriteLine("Student Updated Successfully!");
                        break;

                    case 4:
                        Console.Write("Enter Student ID to Delete: ");
                        int did = int.Parse(Console.ReadLine());
                        util.DeleteStudent(did);
                        util.SaveChanges();
                        Console.WriteLine("Student Deleted Successfully!");
                        break;

                    case 5:
                        Console.WriteLine("Exiting...");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice! Try again.");
                        break;
                }

            } while (choice != 5);
        }

        static void Display(DataTable table)
        {
            if (table.Rows.Count == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            foreach (DataRow row in table.Rows)
            {
                Console.WriteLine($"{row["StuID"]}\t{row["StutName"]}\t{row["Marks"]}");
            }
        }
    }
}
