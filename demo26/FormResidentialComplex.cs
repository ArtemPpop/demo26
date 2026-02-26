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

            // Заполняем поля данными из объекта
            textBoxName.Text = complex.Name;
            textBoxCity.Text = complex.City;
            comboBoxStatus.Text = complex.Status;
            textBoxBuildingCost.Text = complex.BuildingCost.ToString();
            textBoxValueAdded.Text = complex.ComplexValueAdded.ToString();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            // === ВАЛИДАЦИЯ ===

            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите название ЖК", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxCity.Text))
            {
                MessageBox.Show("Введите город", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxCity.Focus();
                return;
            }

            if (comboBoxStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите статус", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBoxBuildingCost.Text, out int buildingCost) || buildingCost < 0)
            {
                MessageBox.Show("Затраты должны быть неотрицательным числом", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxBuildingCost.Focus();
                return;
            }

            if (!int.TryParse(textBoxValueAdded.Text, out int valueAdded) || valueAdded < 0)
            {
                MessageBox.Show("Коэффициент должен быть неотрицательным числом", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxValueAdded.Focus();
                return;
            }

            // === ЗАКРЫВАЕМ ФОРМУ С РЕЗУЛЬТАТОМ OK ===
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
