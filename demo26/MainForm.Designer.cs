namespace demo26
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            labelUser = new Label();
            button1 = new Button();
            comboBox1 = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(596, 500);
            panel1.TabIndex = 0;
            // 
            // labelUser
            // 
            labelUser.Font = new Font("Segoe UI", 14F);
            labelUser.Location = new Point(620, 20);
            labelUser.Name = "labelUser";
            labelUser.Size = new Size(250, 40);
            labelUser.TabIndex = 1;
            labelUser.Text = "Пользователь";
            labelUser.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.Location = new Point(620, 420);
            button1.Name = "button1";
            button1.Size = new Size(220, 30);
            button1.TabIndex = 6;
            button1.Text = "Добавить ЖК";
            button1.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Название", "Город", "Статус", "Количество домов" });
            comboBox1.Location = new Point(620, 100);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(220, 23);
            comboBox1.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(620, 80);
            label1.Name = "label1";
            label1.Size = new Size(73, 15);
            label1.TabIndex = 2;
            label1.Text = "Сортировка";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(620, 140);
            label2.Name = "label2";
            label2.Size = new Size(154, 15);
            label2.TabIndex = 4;
            label2.Text = "Введите строку для поиска";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(620, 160);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(220, 23);
            textBox1.TabIndex = 5;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 500);
            Controls.Add(panel1);
            Controls.Add(labelUser);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Name = "MainForm";
            Text = "Жилищные комплексы";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelUser;
        private Panel panel1;
        private Button button1;
        private ComboBox comboBox1;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
    }
}
    #endregion