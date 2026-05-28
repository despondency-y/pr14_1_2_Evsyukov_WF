
namespace prakt12_Evsyukov_WF
{
    partial class Form1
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

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button_Skobki = new System.Windows.Forms.Button();
            this.button_Write = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label_message1 = new System.Windows.Forms.Label();
            this.label_message2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(310, 147);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(168, 20);
            this.textBox1.TabIndex = 0;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // button_Skobki
            // 
            this.button_Skobki.Location = new System.Drawing.Point(310, 192);
            this.button_Skobki.Name = "button_Skobki";
            this.button_Skobki.Size = new System.Drawing.Size(168, 23);
            this.button_Skobki.TabIndex = 1;
            this.button_Skobki.Text = "Проверить баланс скобок";
            this.button_Skobki.UseVisualStyleBackColor = true;
            this.button_Skobki.Click += new System.EventHandler(this.button_Skobki_Click);
            // 
            // button_Write
            // 
            this.button_Write.Location = new System.Drawing.Point(310, 241);
            this.button_Write.Name = "button_Write";
            this.button_Write.Size = new System.Drawing.Size(168, 23);
            this.button_Write.TabIndex = 2;
            this.button_Write.Text = "Записать выражение в файл";
            this.button_Write.UseVisualStyleBackColor = true;
            this.button_Write.Click += new System.EventHandler(this.button_Write_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(310, 128);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Введите выражение:";
            // 
            // label_message1
            // 
            this.label_message1.AutoSize = true;
            this.label_message1.Location = new System.Drawing.Point(310, 285);
            this.label_message1.Name = "label_message1";
            this.label_message1.Size = new System.Drawing.Size(0, 13);
            this.label_message1.TabIndex = 4;
            // 
            // label_message2
            // 
            this.label_message2.AutoSize = true;
            this.label_message2.Location = new System.Drawing.Point(313, 302);
            this.label_message2.Name = "label_message2";
            this.label_message2.Size = new System.Drawing.Size(0, 13);
            this.label_message2.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label_message2);
            this.Controls.Add(this.label_message1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button_Write);
            this.Controls.Add(this.button_Skobki);
            this.Controls.Add(this.textBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button_Skobki;
        private System.Windows.Forms.Button button_Write;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label_message1;
        private System.Windows.Forms.Label label_message2;
    }
}

