namespace demo26
{
    partial class UserControlComplex
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            labelName = new Label();
            labelCity = new Label();
            labelStatus = new Label();
            labelHouses = new Label();
            buttonEdit = new Button();
            buttonDelete = new Button();
            SuspendLayout();
            // 
            // labelName
            // 
            labelName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelName.Location = new Point(10, 10);
            labelName.Name = "labelName";
            labelName.Size = new Size(400, 25);
            labelName.TabIndex = 0;
            labelName.Text = "Название ЖК";
            // 
            // labelCity
            // 
            labelCity.Location = new Point(10, 40);
            labelCity.Name = "labelCity";
            labelCity.Size = new Size(400, 20);
            labelCity.TabIndex = 3;
            labelCity.Text = "Город: ";
            // 
            // labelStatus
            // 
            labelStatus.Location = new Point(10, 60);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(400, 20);
            labelStatus.TabIndex = 4;
            labelStatus.Text = "Статус: ";
            // 
            // labelHouses
            // 
            labelHouses.Location = new Point(10, 80);
            labelHouses.Name = "labelHouses";
            labelHouses.Size = new Size(400, 20);
            labelHouses.TabIndex = 5;
            labelHouses.Text = "Домов: ";
            // 
            // buttonEdit
            // 
            buttonEdit.Location = new Point(430, 10);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(50, 25);
            buttonEdit.TabIndex = 1;
            buttonEdit.Text = "✏";
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(490, 10);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(50, 25);
            buttonDelete.TabIndex = 2;
            buttonDelete.Text = "X";
            // 
            // UserControlComplex
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(labelName);
            Controls.Add(buttonEdit);
            Controls.Add(buttonDelete);
            Controls.Add(labelCity);
            Controls.Add(labelStatus);
            Controls.Add(labelHouses);
            Name = "UserControlComplex";
            Size = new Size(554, 123);
            ResumeLayout(false);
        }

        private Label labelName;
        private Label labelCity;
        private Label labelStatus;
        private Label labelHouses;
        private Button buttonEdit;
        private Button buttonDelete;
    }
}
    #endregion