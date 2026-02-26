using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalAssingmentTest
{
    public class FileManager
    {
        public List<Employee> LoadEmployees(string filePath)
        {
            List<Employee> employees = new List<Employee>();
            var lines = System.IO.File.ReadAllLines(filePath);

            foreach (var line in lines.Skip(1))
            {
                var values = line.Split(',');
                string fullName = $"{values[2]} {values[3]}";
                string departmentString = values[10].Trim();

                Console.WriteLine($"Parsing employee: {fullName}, Department: {departmentString}");

                if (TryParseDepartment(departmentString, out Department department))
                {
                    employees.Add(new Employee(fullName, department));
                }
                else
                {
                    Console.WriteLine($"Invalid department for {fullName}: {departmentString}");
                }
            }

            return employees;
        }

        public void LoadEmployeesIntoComboBox(ComboBox comboBox, string filePath)
        {
            List<Employee> employees = LoadEmployees(filePath);

            foreach (var employee in employees)
            {
                comboBox.Items.Add(employee.FullName);
            }
        }

        private static bool TryParseDepartment(string csvValue, out Department department)
        {
            var departmentMap = new Dictionary<string, Department>(StringComparer.OrdinalIgnoreCase)
        {
            { "Human Resources", Department.HUMANRESOURCES },
            { "Marketing", Department.MARKETING },
            { "Sales", Department.SALES },
            { "Support", Department.SUPPORT },
            { "Research and Development", Department.RESEARCHANDDEVELOPMENT },
        };

            return departmentMap.TryGetValue(csvValue.Trim(), out department);
        }
    }
}
