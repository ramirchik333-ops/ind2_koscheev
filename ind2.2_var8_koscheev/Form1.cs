using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ind2._2_var8_koscheev
{
    public partial class Form1 : Form
    {
        private class Employee
        {
            public string LastName { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string Gender { get; set; }
            public int Age { get; set; }
            public decimal Salary { get; set; }
            public override string ToString()
            {
                return $"{LastName,-15} {FirstName,-10} {MiddleName,-15} {Gender,-5} {Age,3} лет {Salary,10:F2} руб.";
            }
        }
        private string _filepath = "";
        private List<Employee> _allEmpoyees = new List<Employee>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                _filepath = openFileDialog1.FileName;
                _allEmpoyees.Clear();
                try
                {
                    string[] lines = File.ReadAllLines(_filepath, Encoding.UTF8);
                    foreach (string line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        string[] parts = line.Split(',');
                        if (parts.Length >= 6)
                        {
                            Employee emp = new Employee()
                            {
                                LastName = parts[0].Trim(),
                                FirstName = parts[1].Trim(),
                                MiddleName = parts[2].Trim(),
                                Gender = parts[3].Trim(),
                                Age = int.Parse(parts[4].Trim()),
                                Salary = decimal.Parse(parts[5].Trim())
                            };
                            _allEmpoyees.Add(emp);
                        }
                    }
                    lblStatus.Text = $"загружено сотрудников: {_allEmpoyees.Count}";
                    btnProcess.Enabled = true;
                    rtbOutput.Text = "файл загружен. нажмите обработать \n\n";
                    rtbOutput.AppendText("пример первых строк: \n");
                    for (int i = 0; i < Math.Min(5, _allEmpoyees.Count); i++)
                    {
                        rtbOutput.AppendText(_allEmpoyees[i].ToString() + "\n");
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show($"ошибка при чтении файла: {ex.Message}");
                }
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (_allEmpoyees.Count == 0)
            {
                MessageBox.Show("нет данных. загрузите файл.");
                return;
            }
            Queue<Employee> young = new Queue<Employee>();
            Queue<Employee> old = new Queue<Employee>();
            foreach (Employee emp in _allEmpoyees)
            {
                if (emp.Age < 30)
                    young.Enqueue(emp);
                else
                    old.Enqueue(emp);
            }
            rtbOutput.Clear();
            rtbOutput.AppendText("====== сотрудники младше 30 лет ======\n");
            rtbOutput.AppendText("фамилия      имя       отчество          пол    возраст    зарплата\n");
            rtbOutput.AppendText(new string('-', 80) + "\n");
            while (young.Count > 0)
            {
                Employee emp = young.Dequeue();
                rtbOutput.AppendText(emp.ToString() + "\n");
            }
            rtbOutput.AppendText("\n\n====== остальные сотрудники (30+) ======\n");
            rtbOutput.AppendText("фамилия      имя       отчество          пол    возраст    зарплата\n");
            rtbOutput.AppendText(new string('-', 80) + "\n");
            while (old.Count > 0)
            {
                Employee emp = old.Dequeue();
                rtbOutput.AppendText(emp.ToString() + "\n");
            }
            lblStatus.Text = $"обработано. сотрудников младше 30: {young.Count + old.Count}?" + $"(очереди пусты) - данные выведены";
            lblStatus.Text = "готово. порядок в каждой группе сохранен";
        }
    }
}
