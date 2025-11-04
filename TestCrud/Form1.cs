using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestCrud;

namespace TestCrud
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        } 

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string filePath = @"C:\Users\ADMIN TRAINEE 11\source\datagrid.txt";

            int newId = FileHelper.GetNextID(filePath);

            using (FormAdd formAdd = new FormAdd())
            {
                formAdd.Id = newId.ToString();

                if (formAdd.ShowDialog() == DialogResult.OK)
                {
                    // Add row to DataGridView
                    dataGridView1.Rows.Add(formAdd.Id,
                                           formAdd.FirstName,
                                           formAdd.LastName,
                                           formAdd.Gender,
                                           formAdd.Address,
                                           formAdd.Number);

                    FileHelper.SortFileByID(filePath);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Select Data File",
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;

                FileHelper.SortFileByID(filePath);
                    
                try
                {
                    // Clear existing rows before loading
                    dataGridView1.Rows.Clear();

                    string[] lines = File.ReadAllLines(filePath);

                    foreach (string line in lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            string[] parts = line.Split(',');

                            if (parts.Length == 6) // expecting id, first_name, last_name, gender, address, number
                            {
                                dataGridView1.Rows.Add(parts[0], parts[1], parts[2], parts[3], parts[4], parts[5]);
                            }
                        }
                    }

                    MessageBox.Show("Data loaded successfully!", "Load",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading file: " + ex.Message,
                                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to update.", "Update",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get selected row
            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            // Open FormAdd in "edit mode"
            FormAdd formAdd = new FormAdd();

            // Pre-fill fields manually
            formAdd.Id = selectedRow.Cells[0].Value?.ToString();
            formAdd.FirstName = selectedRow.Cells[1].Value?.ToString();
            formAdd.LastName = selectedRow.Cells[2].Value?.ToString();
            formAdd.Gender = selectedRow.Cells[3].Value?.ToString();
            formAdd.Address = selectedRow.Cells[4].Value?.ToString();
            formAdd.Number = selectedRow.Cells[5].Value?.ToString();

            if (formAdd.ShowDialog() == DialogResult.OK)
            {
                // Update row in DataGridView
                selectedRow.Cells[0].Value = formAdd.Id;
                selectedRow.Cells[1].Value = formAdd.FirstName;
                selectedRow.Cells[2].Value = formAdd.LastName;
                selectedRow.Cells[3].Value = formAdd.Gender;
                selectedRow.Cells[4].Value = formAdd.Address;
                selectedRow.Cells[5].Value = formAdd.Number;

                // Save entire grid back to file
                SaveAllDataToFile();
            }
        }


        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SaveAllDataToFile()
        {
            string filePath = @"C:\Users\ADMIN TRAINEE 11\source\datagrid.txt";

            try
            {
                using (StreamWriter writer = new StreamWriter(filePath, false)) // overwrite file
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string line = string.Join(",",
                                row.Cells[0].Value,
                                row.Cells[1].Value,
                                row.Cells[2].Value,
                                row.Cells[3].Value,
                                row.Cells[4].Value,
                                row.Cells[5].Value);

                            writer.WriteLine(line);
                        }
                    }
                }

                MessageBox.Show("Data saved successfully!", "Save",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving file: " + ex.Message,
                                "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.", "Delete",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // confirm delete
            DialogResult dr = MessageBox.Show("Are you sure you want to delete this record?",
                                              "Confirm Delete", MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

            if (dr == DialogResult.No) return;

            try
            {
                // get ID of selected row (assuming ID is in column 0)
                string selectedId = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();

                string filePath = @"C:\Users\ADMIN TRAINEE 11\source\datagrid.txt";

                // read all lines
                var lines = File.ReadAllLines(filePath).ToList();

                // remove the line that starts with selectedId
                // (assuming your file format is ID,FirstName,LastName,...)
                lines = lines.Where(line => !line.StartsWith(selectedId + ",")).ToList();

                // overwrite file
                File.WriteAllLines(filePath, lines);
                //FileHelper.SortFileByID(filePath);

                // remove row from grid
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);

                MessageBox.Show("Record deleted successfully.", "Delete",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting record: " + ex.Message,
                                "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
