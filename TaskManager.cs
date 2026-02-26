using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace FinalAssingmentTest
{
    public class TaskManager
    {
        private List<Task> tasks = new List<Task>();
        private List<Employee> employees = new List<Employee>();

        public void AddTask(Task task)
        {
            tasks.Add(task);
        }

        public void RemoveTask(Task task)
        {
            tasks.Remove(task);
        }

        public List<Task> GetTasks()
        {
            return tasks;
        }


        public void SaveTasksToFile(string filePath)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(tasks, options);
            File.WriteAllText(filePath, json);
        }

        public void LoadTasksFromFile(string filePath)
        {
            var json = File.ReadAllText(filePath);
            var tasks = JsonSerializer.Deserialize<List<Task>>(json, new JsonSerializerOptions
            {
                WriteIndented = true,
                Converters = { new JsonStringEnumConverter() }  
            });

            if (tasks != null)
            {
                this.tasks = tasks;
            }
        }
    }
}
