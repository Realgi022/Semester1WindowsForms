using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalAssingmentTest
{
    public class Task
    {
        public string Title { get; set; }
        public Status TaskStatus { get; set; }
        public List<Employee> AssignedEmployees { get; set; }
        public string Department { get; set; }

        //Used for deseralization
        public Task() { }

        public Task(string title, Status status, string department)
        {
            Title = title;
            TaskStatus = status;
            Department = department;
            AssignedEmployees = new List<Employee>();
        }

        public void UpdateStatus(Status newStatus)
        {
            TaskStatus = newStatus;
        }

        public void AssignEmployees(List<Employee> employees)
        {
            AssignedEmployees.AddRange(employees);
        }

        public override string ToString()
        {
            string assignedEmployees = string.Join(", ", AssignedEmployees.Select(emp => emp.FullName));

            return $"{Title}, {TaskStatus}, {Department}, Assigned: {assignedEmployees}";
        }
    }
}
