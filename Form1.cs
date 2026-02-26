using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace FinalAssingmentTest
{
    public partial class Form1 : Form
    {

        private TaskManager taskManager;
        private FileManager fileManager;
        private List<Employee> employees;


        public Form1()
        {
            InitializeComponent();
            fileManager = new FileManager();

            string filePath = @"D:\Desktop\Final assingment\MOCK_EMPLOYEE_DATA.csv";
            employees = fileManager.LoadEmployees(filePath);

            fileManager.LoadEmployeesIntoComboBox(cbEmployees, filePath);

            taskManager = new TaskManager();
            cbDepartment.Items.AddRange(Enum.GetNames(typeof(Department)));
            cbStatus.Items.AddRange(Enum.GetNames(typeof(Status)));
            cbStatus.SelectedIndex = -1;

        }


        private void btnAddTask_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbTaskName.Text))
            {
                MessageBox.Show("Please enter a task title.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (cbDepartment.SelectedItem == null || cbStatus.SelectedItem == null || cbEmployees.SelectedItem == null)
                {
                    throw new Exception();
                }

                Department selectedDepartment = (Department)Enum.Parse(typeof(Department), cbDepartment.SelectedItem.ToString());
                Status selectedStatus = (Status)Enum.Parse(typeof(Status), cbStatus.SelectedItem.ToString());

                Task newTask = new Task(tbTaskName.Text, selectedStatus, selectedDepartment.ToString());

                Employee selectedEmployee = employees.FirstOrDefault(emp => emp.FullName == cbEmployees.SelectedItem.ToString());

                if (selectedEmployee != null)
                {
                    if (taskManager.GetTasks().Any(t => t.AssignedEmployees.Contains(selectedEmployee)))
                    {
                        MessageBox.Show("This employee is already assigned to another task.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    newTask.AssignEmployees(new List<Employee> { selectedEmployee });
                }

                taskManager.AddTask(newTask);

                lbTaskDisplayment.Items.Add(newTask);

                MessageBox.Show("Task created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                tbTaskName.Clear();
                cbDepartment.Text = string.Empty;
                cbStatus.Text = string.Empty;
                cbEmployees.Text = string.Empty;
            }
            catch (Exception)
            {
                MessageBox.Show("Please fill all the fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnRemoveTask_Click(object sender, EventArgs e)
        {
            if (lbTaskDisplayment.SelectedItem == null)
            {
                MessageBox.Show("Please select a task to remove.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Task selectedTask = (Task)lbTaskDisplayment.SelectedItem;
            taskManager.RemoveTask(selectedTask);
            lbTaskDisplayment.Items.Remove(selectedTask);

            MessageBox.Show("Task removed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void btnUpdateTask_Click(object sender, EventArgs e)
        {
            if (cbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please choose the status of your task.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (lbTaskDisplayment.SelectedItem == null)
            {
                MessageBox.Show("Please select a task to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Task selectedTask = (Task)lbTaskDisplayment.SelectedItem;

            Status newStatus = (Status)Enum.Parse(typeof(Status), cbStatus.SelectedItem.ToString());
            selectedTask.UpdateStatus(newStatus);

            if (cbEmployees.SelectedItem != null)
            {
                string selectedEmployeeName = cbEmployees.SelectedItem.ToString();
                Employee selectedEmployee = employees.FirstOrDefault(emp => emp.FullName == selectedEmployeeName);

                if (selectedEmployee != null)
                {
                    if (Enum.TryParse(selectedTask.Department, out Department taskDepartment))
                    {
                        if (selectedEmployee.Department != taskDepartment)
                        {
                            MessageBox.Show($"Error: Employee {selectedEmployee.FullName} cannot be assigned to task '{selectedTask.Title}' because they belong to a different department.",
                                            "Invalid Assignment",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error: Task department is invalid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (taskManager.GetTasks().Any(t => t.AssignedEmployees.Contains(selectedEmployee)))
                    {
                        MessageBox.Show("This employee is already assigned to another task.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    selectedTask.AssignedEmployees.Clear();
                    selectedTask.AssignEmployees(new List<Employee> { selectedEmployee });
                }
            }

            lbTaskDisplayment.Items[lbTaskDisplayment.SelectedIndex] = selectedTask;

            MessageBox.Show("Task status and assigned employees updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void btnSave_Click(object sender, EventArgs e)
        {
            string filePath = @"D:\Desktop\FinalAssignment\Tasks.json";
            taskManager.SaveTasksToFile(filePath);
            MessageBox.Show("Saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void btnLoad_Click(object sender, EventArgs e)
        {
            string filePath = @"D:\Desktop\FinalAssignment\Tasks.json";
            taskManager.LoadTasksFromFile(filePath);

            lbTaskDisplayment.Items.Clear();
            foreach (var task in taskManager.GetTasks())
            {
                lbTaskDisplayment.Items.Add(task);
            }

            MessageBox.Show("Tasks loaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void cbDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbEmployees.Items.Clear();

            if (cbDepartment.SelectedItem != null && employees != null)
            {
                Department selectedDepartment = (Department)Enum.Parse(typeof(Department), cbDepartment.SelectedItem.ToString());

                var filteredEmployees = employees.Where(emp => emp.Department == selectedDepartment).ToList();

                foreach (var employee in filteredEmployees)
                {
                    cbEmployees.Items.Add(employee.FullName);
                }
            }
            else
            {
                MessageBox.Show("No employees found or department not selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        private void tbFilter_TextChanged(object sender, EventArgs e)
        {
            lbTaskDisplayment.Items.Clear();

            string filterText = tbFilter.Text.ToUpper();

            var filteredTasks = taskManager.GetTasks()
                                           .Where(task => task.Title.ToUpper().Contains(filterText))
                                           .ToList();

            foreach (var task in filteredTasks)
            {
                lbTaskDisplayment.Items.Add(task); 
            }
        }
    }
}