using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _05LabExer
{
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            FrmFileName frm = new FrmFileName();
            frm.ShowDialog();

            string[] StudentInfo =
            {
                "Student No: " + txtStudentNo.Text,
                "Full Name: " + txtFirstName.Text + txtLastName.Text,
                "Program: " + cmbProgram.Text,
                "Gender: " + cmbGender.Text,
                "Age: " + txtAge.Text,
                "Birthday: " + dateTimePicker1.Text,
                "Contact: " + txtContact.Text
            };
            

            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            
            using (StreamWriter outputFile = new StreamWriter(Path.Combine(docPath, "fortu.txt")))
            {

                foreach (string s in StudentInfo) 
                {
                    outputFile.WriteLine(s);
                }
            
               
                
            }
        }
    }
}
