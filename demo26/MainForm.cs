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

            // Инициализация БД и загрузка данных (как в примере)
            db = new Demo26Context();
            list = db.ResidentialComplexes.Where(c => !c.IsDeleted).ToList();
            UpdateForm(list);
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            db.Dispose(); // Освобождаем ресурсы
            // Если нужно вернуться на форму входа:
            // Form1.Instance.Show();
        }

        public void UpdateForm(List<ResidentialComplex> list)
        {
            // Обновление формы (как в примере)
            textBox1.Text = "";
            comboBox1.SelectedIndex = -1;
            panel1.Controls.Clear();

            int y = 0;
            foreach (ResidentialComplex complex in list)
            {
                UserControlComplex uc = new UserControlComplex(complex, this);
                uc.Top = y;
                uc.Left = 5; // Небольшой отступ слева
                panel1.Controls.Add(uc);
                y += uc.Height;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Создание нового ЖК
            ResidentialComplex newComplex = new ResidentialComplex();

            using (var form = new FormResidentialComplex(newComplex))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // Читаем данные из публичных контролов формы
                    newComplex.Name = form.textBoxName.Text.Trim();
                    newComplex.City = form.textBoxCity.Text.Trim();
                    newComplex.Status = form.comboBoxStatus.SelectedItem.ToString();
                    newComplex.BuildingCost = int.Parse(form.textBoxBuildingCost.Text);
                    newComplex.ComplexValueAdded = int.Parse(form.textBoxValueAdded.Text);
                    newComplex.IsDeleted = false;

                    // Сохраняем в БД
                    db.ResidentialComplexes.Add(newComplex);
                    db.SaveChanges();

                    // Обновляем список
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
                    case 0: // Название
                        list = db.ResidentialComplexes
                            .Where(c => !c.IsDeleted)
                            .OrderBy(p => p.Name)
                            .ToList();
                        break;
                    case 1: // Город
                        list = db.ResidentialComplexes
                            .Where(c => !c.IsDeleted)
                            .OrderBy(p => p.City)
                            .ToList();
                        break;
                    case 2: // Статус
                        list = db.ResidentialComplexes
                            .Where(c => !c.IsDeleted)
                            .OrderBy(p => p.Status)
                            .ToList();
                        break;
                    case 3: // Количество домов (агрегация)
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
                // Поиск по названию или городу (как в примере)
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

        // Метод для вызова из UserControlComplex после удаления/редактирования
        public void RefreshList()
        {
            list = db.ResidentialComplexes.Where(c => !c.IsDeleted).ToList();
            UpdateForm(list);
        }
    }
}