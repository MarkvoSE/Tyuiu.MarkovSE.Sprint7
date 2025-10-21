namespace Tyuiu.MarkovSE.Sprint7.Project.V8
{
    partial class FormGuide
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGuide));
            labelGuide_MSE = new Label();
            buttonClose_MSE = new Button();
            SuspendLayout();
            // 
            // labelGuide_MSE
            // 
            labelGuide_MSE.AutoSize = true;
            labelGuide_MSE.Location = new Point(3, 30);
            labelGuide_MSE.Name = "labelGuide_MSE";
            labelGuide_MSE.Size = new Size(749, 360);
            labelGuide_MSE.TabIndex = 0;
            labelGuide_MSE.Text = resources.GetString("labelGuide_MSE.Text");
            // 
            // buttonClose_MSE
            // 
            buttonClose_MSE.Location = new Point(694, 409);
            buttonClose_MSE.Name = "buttonClose_MSE";
            buttonClose_MSE.Size = new Size(94, 29);
            buttonClose_MSE.TabIndex = 1;
            buttonClose_MSE.Text = "ОК";
            buttonClose_MSE.UseVisualStyleBackColor = true;
            buttonClose_MSE.Click += buttonClose_MSE_Click;
            // 
            // FormGuide
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonClose_MSE);
            Controls.Add(labelGuide_MSE);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormGuide";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Руководство пользователя";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelGuide_MSE;
        private Button buttonClose_MSE;
    }
}
