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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ReadFile
{
    public partial class frmStudentRegistere : Form
    {
        public frmStudentRegistere()
        {
            InitializeComponent();
        }

        private void frmStudentRegistere_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                string studentNo = txtNo.Text.Trim();
                string lastName = txtLname.Text.Trim();
                string firstName = txtFname.Text.Trim();
                string middleInitial = txtMI.Text.Trim();
                string program = cbProgram.Text;
                string gender = cbGender.Text;
                string age = txtAge.Text.Trim();
                string birthday = dateTimePicker1.Value.ToString("yyyy-MM-dd");
                string contact = txtContact.Text.Trim();


                string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);


                string fileName = $"{studentNo}.txt";
                string fullPath = Path.Combine(docPath, fileName);


                string[] lines = new string[]
                {
                    $"Student No.: {studentNo}",
                    $"Full Name: {lastName}, {firstName}, {middleInitial}",
                    $"Program: {program}",
                    $"Gender: {gender}",
                    $"Age: {age}",
                    $"Birthday: {birthday}",
                    $"Contact No.: {contact}"
                };


                File.WriteAllLines(fullPath, lines);

                MessageBox.Show($"Registration saved!\nFile saved to:\n{fullPath}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("Access denied: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            new FrmStudentRecord().Show();
        }
    }
    }
