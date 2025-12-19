using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace pr14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ///<summary>
            /// работник
            /// /<summary>
            public struct Employee
        {
            public string Name;
            public int ID;
            public string Position;
            public decimal Salary;

            ///<summary>
            /// Метод для отображения инфомации о работнике
            /// /<summary>
            public void Displayinfo()
            {
                Console.WriteLine($"Employee Information:");
                Console.WriteLine($"Name:{Name}");
                Console.WriteLine($"ID:{ID}");
                Console.WriteLine($"Position:{Position}");
                Console.WriteLine($"Salary:{Salary:C}");
                Console.WriteLine();

            }
            public class Program
            {
                public static void Main(string[] args)
                {
                    List<Employee> employees = new List<Employee>();
                    Console.WriteLine("Введите оличество сотрудников(для завершения -1): ");
                    while (true)
                    {
                        string input = Console.ReadLine();
                        if (input == "-1") break;
                        int numberOfEmployees;
                        if(int.TryParse(input, out numberOfEmployees)&& numberOfEmployees >0) 
                        {
                            for(int i = 0; i < numberOfEmployees; i++)
                            {
                                Employee employee = new Employee();
                                Console.WriteLine($"Введите информацию о сотруднике:");

                                Console.WriteLine("Введите имя сотрудника:");
                                employee.Name = Console.ReadLine();


                                Console.WriteLine("Введите Id сотрудника:");
                                employee.ID = int.Parse(Console.ReadLine());

                                Console.WriteLine("Введите должность сотрудника:");
                                employee.Position = Console.ReadLine();

                                Console.WriteLine("Введите зарплату сотрудника:");
                                employee.Salary = decimal.Parse(Console.ReadLine());    

                                employees.Add(employee);
                                Console.WriteLine();




                            }

                        }
                    }
                }
            }
        }
       
    }
    
}
