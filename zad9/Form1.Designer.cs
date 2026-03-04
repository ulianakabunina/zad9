namespace zad9
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnConvertToF;
        private System.Windows.Forms.Button btnConvertToC;
        private System.Windows.Forms.Label lblResult;

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnConvertToF = new System.Windows.Forms.Button();
            this.btnConvertToC = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblTitle.Location = new System.Drawing.Point(60, 20);
            this.lblTitle.Text = "Конвертер температуры";

            // txtInput
            this.txtInput.Location = new System.Drawing.Point(40, 80);
            this.txtInput.Size = new System.Drawing.Size(200, 23);

            // btnConvertToF
            this.btnConvertToF.Location = new System.Drawing.Point(40, 120);
            this.btnConvertToF.Size = new System.Drawing.Size(200, 30);
            this.btnConvertToF.Text = "Цельсий → Фаренгейт";
            this.btnConvertToF.Click += new System.EventHandler(this.btnConvertToF_Click);

            // btnConvertToC
            this.btnConvertToC.Location = new System.Drawing.Point(40, 160);
            this.btnConvertToC.Size = new System.Drawing.Size(200, 30);
            this.btnConvertToC.Text = "Фаренгейт → Цельсий";
            this.btnConvertToC.Click += new System.EventHandler(this.btnConvertToC_Click);

            // lblResult
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblResult.Location = new System.Drawing.Point(40, 210);
            this.lblResult.Text = "Результат:";

            // Form1
            this.ClientSize = new System.Drawing.Size(300, 270);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.btnConvertToF);
            this.Controls.Add(this.btnConvertToC);
            this.Controls.Add(this.lblResult);
            this.Text = "Термометр";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
