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
    public partial class FormResidentialComplex : Form
    {
        public FormResidentialComplex(ResidentialComplex complex)
        {
            InitializeComponent();

            textBoxName.Text = complex.Name;
            textBoxCity.Text = complex.City;
            comboBoxStatus.Text = complex.Status;
            textBoxBuildingCost.Text = complex.BuildingCost.ToString();
            textBoxValueAdded.Text = complex.ComplexValueAdded.ToString();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
