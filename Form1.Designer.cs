namespace FinalAssingmentTest
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabCntrlTasks = new TabPage();
            label5 = new Label();
            tbFilter = new TextBox();
            btnLoad = new Button();
            btnSave = new Button();
            cbEmployees = new ComboBox();
            label4 = new Label();
            lbTaskDisplayment = new ListBox();
            cbDepartment = new ComboBox();
            btnRemoveTask = new Button();
            btnUpdateTask = new Button();
            btnAddTask = new Button();
            label3 = new Label();
            label2 = new Label();
            tbTaskName = new TextBox();
            label1 = new Label();
            cbStatus = new ComboBox();
            tabPage2 = new TabPage();
            tabControl1.SuspendLayout();
            tabCntrlTasks.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabCntrlTasks);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(85, 32);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1261, 541);
            tabControl1.TabIndex = 0;
            // 
            // tabCntrlTasks
            // 
            tabCntrlTasks.Controls.Add(label5);
            tabCntrlTasks.Controls.Add(tbFilter);
            tabCntrlTasks.Controls.Add(btnLoad);
            tabCntrlTasks.Controls.Add(btnSave);
            tabCntrlTasks.Controls.Add(cbEmployees);
            tabCntrlTasks.Controls.Add(label4);
            tabCntrlTasks.Controls.Add(lbTaskDisplayment);
            tabCntrlTasks.Controls.Add(cbDepartment);
            tabCntrlTasks.Controls.Add(btnRemoveTask);
            tabCntrlTasks.Controls.Add(btnUpdateTask);
            tabCntrlTasks.Controls.Add(btnAddTask);
            tabCntrlTasks.Controls.Add(label3);
            tabCntrlTasks.Controls.Add(label2);
            tabCntrlTasks.Controls.Add(tbTaskName);
            tabCntrlTasks.Controls.Add(label1);
            tabCntrlTasks.Controls.Add(cbStatus);
            tabCntrlTasks.Location = new Point(4, 29);
            tabCntrlTasks.Name = "tabCntrlTasks";
            tabCntrlTasks.Padding = new Padding(3);
            tabCntrlTasks.Size = new Size(1253, 508);
            tabCntrlTasks.TabIndex = 0;
            tabCntrlTasks.Text = "Tasks";
            tabCntrlTasks.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(364, 173);
            label5.Name = "label5";
            label5.Size = new Size(69, 20);
            label5.TabIndex = 15;
            label5.Text = "FilterTask";
            // 
            // tbFilter
            // 
            tbFilter.Location = new Point(364, 206);
            tbFilter.Name = "tbFilter";
            tbFilter.Size = new Size(151, 27);
            tbFilter.TabIndex = 14;
            tbFilter.TextChanged += tbFilter_TextChanged;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(53, 457);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(305, 27);
            btnLoad.TabIndex = 13;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(53, 407);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(305, 27);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // cbEmployees
            // 
            cbEmployees.FormattingEnabled = true;
            cbEmployees.Location = new Point(121, 286);
            cbEmployees.Name = "cbEmployees";
            cbEmployees.Size = new Size(151, 28);
            cbEmployees.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(130, 263);
            label4.Name = "label4";
            label4.Size = new Size(81, 20);
            label4.TabIndex = 10;
            label4.Text = "Employees";
            // 
            // lbTaskDisplayment
            // 
            lbTaskDisplayment.FormattingEnabled = true;
            lbTaskDisplayment.Location = new Point(628, 6);
            lbTaskDisplayment.Name = "lbTaskDisplayment";
            lbTaskDisplayment.Size = new Size(619, 484);
            lbTaskDisplayment.TabIndex = 9;
            // 
            // cbDepartment
            // 
            cbDepartment.FormattingEnabled = true;
            cbDepartment.Location = new Point(121, 205);
            cbDepartment.Name = "cbDepartment";
            cbDepartment.Size = new Size(151, 28);
            cbDepartment.TabIndex = 8;
            cbDepartment.SelectedIndexChanged += cbDepartment_SelectedIndexChanged;
            // 
            // btnRemoveTask
            // 
            btnRemoveTask.Location = new Point(364, 40);
            btnRemoveTask.Name = "btnRemoveTask";
            btnRemoveTask.Size = new Size(105, 27);
            btnRemoveTask.TabIndex = 7;
            btnRemoveTask.Text = "Remove Task";
            btnRemoveTask.UseVisualStyleBackColor = true;
            btnRemoveTask.Click += btnRemoveTask_Click;
            // 
            // btnUpdateTask
            // 
            btnUpdateTask.Location = new Point(475, 40);
            btnUpdateTask.Name = "btnUpdateTask";
            btnUpdateTask.Size = new Size(100, 27);
            btnUpdateTask.TabIndex = 6;
            btnUpdateTask.Text = "Update Task";
            btnUpdateTask.UseVisualStyleBackColor = true;
            btnUpdateTask.Click += btnUpdateTask_Click;
            // 
            // btnAddTask
            // 
            btnAddTask.Location = new Point(278, 40);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(80, 27);
            btnAddTask.TabIndex = 5;
            btnAddTask.Text = "Add Task";
            btnAddTask.UseVisualStyleBackColor = true;
            btnAddTask.Click += btnAddTask_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(131, 183);
            label3.Name = "label3";
            label3.Size = new Size(89, 20);
            label3.TabIndex = 4;
            label3.Text = "Department";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(131, 17);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 3;
            label2.Text = "Task Name";
            // 
            // tbTaskName
            // 
            tbTaskName.Location = new Point(121, 40);
            tbTaskName.Name = "tbTaskName";
            tbTaskName.Size = new Size(151, 27);
            tbTaskName.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(131, 88);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 1;
            label1.Text = "Status";
            // 
            // cbStatus
            // 
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(121, 111);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(151, 28);
            cbStatus.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1253, 508);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1435, 788);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabCntrlTasks.ResumeLayout(false);
            tabCntrlTasks.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabCntrlTasks;
        private TabPage tabPage2;
        private Label label3;
        private Label label2;
        private TextBox tbTaskName;
        private Label label1;
        private ComboBox cbStatus;
        private Button btnAddTask;
        private ComboBox cbDepartment;
        private Button btnRemoveTask;
        private Button btnUpdateTask;
        private ListBox lbTaskDisplayment;
        private ComboBox cbEmployees;
        private Label label4;
        private Button btnLoad;
        private Button btnSave;
        private Label label5;
        private TextBox tbFilter;
    }
}
