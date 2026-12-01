namespace ProjetoVenda.formulario
{
    partial class frmRelatorio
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
            txtMes = new TextBox();
            lblTituloRelatorio = new Label();
            btnGerarRelatorio = new Button();
            txtAno = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtMes
            // 
            txtMes.Location = new Point(76, 113);
            txtMes.Name = "txtMes";
            txtMes.Size = new Size(175, 23);
            txtMes.TabIndex = 0;
            // 
            // lblTituloRelatorio
            // 
            lblTituloRelatorio.AutoSize = true;
            lblTituloRelatorio.Location = new Point(208, 36);
            lblTituloRelatorio.Name = "lblTituloRelatorio";
            lblTituloRelatorio.Size = new Size(95, 15);
            lblTituloRelatorio.TabIndex = 1;
            lblTituloRelatorio.Text = "Relatório Mensal";
            // 
            // btnGerarRelatorio
            // 
            btnGerarRelatorio.Location = new Point(185, 166);
            btnGerarRelatorio.Name = "btnGerarRelatorio";
            btnGerarRelatorio.Size = new Size(137, 39);
            btnGerarRelatorio.TabIndex = 2;
            btnGerarRelatorio.Text = "button1";
            btnGerarRelatorio.UseVisualStyleBackColor = true;
            btnGerarRelatorio.Click += btnGerarRelatorio_Click;
            // 
            // txtAno
            // 
            txtAno.Location = new Point(266, 113);
            txtAno.Name = "txtAno";
            txtAno.Size = new Size(175, 23);
            txtAno.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(81, 90);
            label1.Name = "label1";
            label1.Size = new Size(104, 15);
            label1.TabIndex = 3;
            label1.Text = "Digite o Referente:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(266, 90);
            label2.Name = "label2";
            label2.Size = new Size(129, 15);
            label2.TabIndex = 3;
            label2.Text = "Digite o Ano Referente:";
            // 
            // frmRelatorio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(509, 314);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnGerarRelatorio);
            Controls.Add(lblTituloRelatorio);
            Controls.Add(txtAno);
            Controls.Add(txtMes);
            Name = "frmRelatorio";
            Text = "frmRelatorio";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMes;
        private Label lblTituloRelatorio;
        private Button btnGerarRelatorio;
        private TextBox txtAno;
        private Label label1;
        private Label label2;
    }
}