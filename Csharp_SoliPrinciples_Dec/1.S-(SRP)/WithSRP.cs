using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharp_SoliPrinciples_WithSrp   //srp defination in solid principles is a class should have only one responsibility 
                                                   //and only one reason to change so here we take different classes
                                                   //for different methods.....(one class= one responsibility)
{
    public class Employee                                 //[Every class, module, or function should focus on a single task,
                                                          //so that any change in requirement affects only that specific part of the code.]
    {

        public int Id { get; set; }
        public string Name { get; set; }



    }

    public class EmployeeRepository
    {
        public void Save(Employee emp)
        {
            Console.WriteLine("Employee Saved to database.");
        }


        public class ReportGenerator
        {
            public void Generate(Employee emp)
            {
                Console.WriteLine("Report Generated for emp.Name");


            }



        }

        public class EmailService
        {
            public void Send(Employee emp)
            {
                Console.WriteLine("Email sent to" + emp.Name);
            }
        }


        class Program
        {
            static void Main()
            {
                Employee emp = new Employee() { Id = 1, Name = "John Doe" };

                EmployeeRepository repo = new EmployeeRepository();
                ReportGenerator report = new ReportGenerator();
                EmailService email = new EmailService();


                repo.Save(emp);

                report.Generate(emp);
                email.Send(emp);





            }

        }
    }

}
