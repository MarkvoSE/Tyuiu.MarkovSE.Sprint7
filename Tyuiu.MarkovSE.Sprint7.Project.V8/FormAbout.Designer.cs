namespace Tyuiu.MarkovSE.Sprint7.Project.V8
{
    partial class FormAbout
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
            pictureBoxAvatar_MSE = new PictureBox();
            labelText_MSE = new Label();
            buttonOk_MSE = new Button();
            textBox1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar_MSE).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxAvatar_MSE
            // 
            pictureBoxAvatar_MSE.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBoxAvatar_MSE.Location = new Point(10, 9);
            pictureBoxAvatar_MSE.Margin = new Padding(3, 2, 3, 2);
            pictureBoxAvatar_MSE.Name = "pictureBoxAvatar_MSE";
            pictureBoxAvatar_MSE.Size = new Size(156, 160);
            pictureBoxAvatar_MSE.TabIndex = 0;
            pictureBoxAvatar_MSE.TabStop = false;
            // 
            // labelText_MSE
            // 
            labelText_MSE.AutoSize = true;
            labelText_MSE.Location = new Point(195, 9);
            labelText_MSE.Name = "labelText_MSE";
            labelText_MSE.Size = new Size(0, 15);
            labelText_MSE.TabIndex = 1;
            // 
            // buttonOk_MSE
            // 
            buttonOk_MSE.Location = new Point(507, 176);
            buttonOk_MSE.Margin = new Padding(3, 2, 3, 2);
            buttonOk_MSE.Name = "buttonOk_MSE";
            buttonOk_MSE.Size = new Size(87, 21);
            buttonOk_MSE.TabIndex = 2;
            buttonOk_MSE.Text = "ОК";
            buttonOk_MSE.UseVisualStyleBackColor = true;
            buttonOk_MSE.Click += buttonOk_MSE_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(195, 46);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(318, 79);
            textBox1.TabIndex = 3;
            textBox1.Text = "Тюменский Индустриальный Университет\r\nСтудент группы ИСПб-24-1\r\n\r\nМарков Савелий Евгеньевич\r\n";
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(604, 206);
            Controls.Add(textBox1);
            Controls.Add(buttonOk_MSE);
            Controls.Add(labelText_MSE);
            Controls.Add(pictureBoxAvatar_MSE);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Справка";
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar_MSE).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxAvatar_MSE;
        private Label labelText_MSE;
        private Button buttonOk_MSE;
        private TextBox textBox1;
    }
}