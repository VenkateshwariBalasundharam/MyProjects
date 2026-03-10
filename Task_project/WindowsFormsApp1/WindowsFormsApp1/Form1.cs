using ExcelDataReader;
using Myproject;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Myproject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Browse_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter =
            "All Supported Files|*.csv;*.json;*.xml;*.xlsx";

            if (openFileDialog1.ShowDialog()
                == DialogResult.OK)
            {
                txtPath.Text =
                openFileDialog1.FileName;
            }
        }

        private void Move_Click(object sender, EventArgs e)
        {
            string path = txtPath.Text;

            if (File.Exists(path))
            {
                Manage.MoveFile(path);

                MessageBox.Show("File moved");
            }
        }

        private void Copy_Click(object sender, EventArgs e)
        {
            string path = txtPath.Text;

            if (File.Exists(path))
            {
                Manage.CopyFile(path);

                MessageBox.Show("File copied");
            }
        }

        private void Insert_Click(object sender, EventArgs e)
        {
            string path = txtPath.Text;

            string ext =
                Path.GetExtension(path)
                .ToLower();

            List<Record> records =
                new List<Record>();

            if (ext == ".csv")
                records =
                Filereader.ReadCsv(path);

            else if (ext == ".json")
                records =
                Filereader.ReadJson(path);

            else if (ext == ".xml")
                records =
                Filereader.ReadXml(path);

            else if (ext == ".xlsx")
                records =
                Filereader.ReadExcel(path);

            Database.InsertBulk(records);

            MessageBox.Show("Inserted");
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            string path = txtPath.Text;

            if (File.Exists(path))
            {
                File.Delete(path);

                MessageBox.Show("Deleted");
            }
        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }
    }
}