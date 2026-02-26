using demo26.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace demo26
{
    public partial class MainForm : Form
    {
        private List<ResidentialComplex> list;
        private Demo26Context db;

        public MainForm()
        {
            InitializeComponent();

            db = new Demo26Context();
            list = db.ResidentialComplexes.Where(c => !c.IsDeleted).ToList();
            UpdateForm(list);
        }


        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            db.Dispose();
        }

        public void UpdateForm(List<ResidentialComplex> list)
        {
            textBox1.Text = "";
            comboBox1.SelectedIndex = -1;
            flowLayoutPanel1.Controls.Clear();

            int y = 0;
            foreach (ResidentialComplex complex in list)
            {
                UserControlComplex uc = new UserControlComplex(complex, this);
                flowLayoutPanel1.Controls.Add(uc);    
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            ResidentialComplex newComplex = new ResidentialComplex();

            using (var form = new FormResidentialComplex(newComplex))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {

                    newComplex.Name = form.textBoxName.Text.Trim();
                    newComplex.City = form.textBoxCity.Text.Trim();
                    newComplex.Status = form.comboBoxStatus.SelectedItem.ToString();
                    newComplex.BuildingCost = int.Parse(form.textBoxBuildingCost.Text);
                    newComplex.ComplexValueAdded = int.Parse(form.textBoxValueAdded.Text);
                    newComplex.IsDeleted = false;

                    db.ResidentialComplexes.Add(newComplex);
                    db.SaveChanges();
                    RefreshList();
                }
            }
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex != -1)
            {
                switch (comboBox1.SelectedIndex)
                {
                    case 0:
                        list = db.ResidentialComplexes
                            .Where(c => !c.IsDeleted)
                            .OrderBy(p => p.Name)
                            .ToList();
                        break;
                    case 1: 
                        list = db.ResidentialComplexes
                            .Where(c => !c.IsDeleted)
                            .OrderBy(p => p.City)
                            .ToList();
                        break;
                    case 2: 
                        list = db.ResidentialComplexes
                            .Where(c => !c.IsDeleted)
                            .OrderBy(p => p.Status)
                            .ToList();
                        break;
                    case 3: 
                        list = db.ResidentialComplexes
                            .Where(c => !c.IsDeleted)
                            .OrderBy(p => db.Houses.Count(h => h.Id == p.Id && !h.IsDeleted))
                            .ToList();
                        break;
                }
                UpdateForm(list);
            }
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                list = db.ResidentialComplexes
                    .Where(c => !c.IsDeleted && (
                        c.Name.StartsWith(textBox1.Text) ||
                        c.City.StartsWith(textBox1.Text)))
                    .ToList();
                UpdateForm(list);
            }
            else
            {   
                list = db.ResidentialComplexes.Where(c => !c.IsDeleted).ToList();
                UpdateForm(list);
            }
        }
        public void RefreshList()
        {
            list = db.ResidentialComplexes.Where(c => !c.IsDeleted).ToList();
            UpdateForm(list);
        }
    }
}