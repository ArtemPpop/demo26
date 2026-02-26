using demo26.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;

namespace demo26
{
    public partial class UserControlComplex : UserControl
    {
        private ResidentialComplex complex;  // ✅ Используем правильное имя сущности
        private MainForm mainForm;

        // ✅ Конструктор принимает ResidentialComplex и MainForm
        public UserControlComplex(ResidentialComplex _complex, MainForm _form)
        {
            InitializeComponent();
            complex = _complex;
            mainForm = _form;
            FillData();
            AttachEvents();
        }

        private void FillData()
        {
            // ✅ Заполняем лейблы данными из сущности
            labelName.Text = complex.Name;
            labelCity.Text = $"Город: {complex.City}";
            labelStatus.Text = $"Статус: {complex.Status}";

            // ✅ Считаем количество домов через БД (только неудаленные)
            using (var db = new Demo26Context())
            {
                int housesCount = db.Houses
                    .Count(h => h.Id == complex.Id && !h.IsDeleted);
                labelHouses.Text = $"Домов: {housesCount}";
            }

            // ✅ Цвет статуса (по вашим значениям из БД)
            switch (complex.Status)
            {
                case "план":
                    labelStatus.ForeColor = Color.Blue;
                    break;
                case "строительство":
                    labelStatus.ForeColor = Color.Orange;
                    break;
                case "реализация":
                    labelStatus.ForeColor = Color.Green;
                    break;
                default:
                    labelStatus.ForeColor = Color.Gray;
                    break;
            }
        }

        private void AttachEvents()
        {
            buttonDelete.Click += ButtonDelete_Click;
            buttonEdit.Click += ButtonEdit_Click;
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                $"Удалить ЖК \"{complex.Name}\"?",
                "Удаление",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (var db = new Demo26Context())  // ✅ Правильный контекст
                {
                    var item = db.ResidentialComplexes.Find(complex.Id);  // ✅ Правильное имя таблицы и поля
                    if (item != null)
                    {
                        // ✅ Мягкое удаление (устанавливаем флаг IsDeleted)
                        item.IsDeleted = true;
                        db.SaveChanges();
                    }
                }
                // ✅ Обновляем список на главной форме
                mainForm.RefreshList();
            }
        }

        private void ButtonEdit_Click(object sender, EventArgs e)
        {
            using (var form = new FormResidentialComplex(complex))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    using (var db = new Demo26Context())
                    {
                        var item = db.ResidentialComplexes.Find(complex.Id);
                        if (item != null)
                        {
                            // 🔒 Проверка бизнес-правила
                            if (form.comboBoxStatus.SelectedItem.ToString() == "план")
                            {
                                bool hasSold = db.Apartments
                                    .Join(db.Houses, a => a.Id, h => h.Id, (a, h) => new { a, h })
                                    .Any(x => x.h.Id == complex.Id && x.a.IsSold && !x.a.IsDeleted);

                                if (hasSold)
                                {
                                    MessageBox.Show("Нельзя изменить статус на «план», так как есть проданные квартиры!",
                                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            // Обновляем поля
                            item.Name = form.textBoxName.Text.Trim();
                            item.City = form.textBoxCity.Text.Trim();
                            item.Status = form.comboBoxStatus.SelectedItem.ToString();
                            item.BuildingCost = int.Parse(form.textBoxBuildingCost.Text);
                            item.ComplexValueAdded = int.Parse(form.textBoxValueAdded.Text);

                            db.SaveChanges();
                        }
                    }
                    mainForm.RefreshList();
                }
            }
        }
    }
}