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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRelatorio));
            txtMes = new TextBox();
            txtAno = new TextBox();
            label1 = new Label();
            label2 = new Label();
            tbpRelatorio = new TableLayoutPanel();
            panelAcionarRelatorio = new Panel();
            btnGerarRelatorio = new Button();
            panelRelatorio = new Panel();
            lblTituloRelatorio = new Label();
            tbpRelatorio.SuspendLayout();
            panelAcionarRelatorio.SuspendLayout();
            panelRelatorio.SuspendLayout();
            SuspendLayout();
            // 
            // txtMes
            // 
            txtMes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            txtMes.Location = new Point(55, 50);
            txtMes.Name = "txtMes";
            txtMes.PlaceholderText = "Digite o mês:";
            txtMes.Size = new Size(175, 23);
            txtMes.TabIndex = 1;
            txtMes.TextAlign = HorizontalAlignment.Center;
            // 
            // txtAno
            // 
            txtAno.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            txtAno.Location = new Point(286, 50);
            txtAno.Name = "txtAno";
            txtAno.PlaceholderText = "Digite o ano:";
            txtAno.Size = new Size(175, 23);
            txtAno.TabIndex = 2;
            txtAno.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(55, 30);
            label1.Name = "label1";
            label1.Size = new Size(40, 20);
            label1.TabIndex = 3;
            label1.Text = "Mês:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label2.AutoSize = true;
            label2.Font = new Font("Franklin Gothic Medium", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(286, 30);
            label2.Name = "label2";
            label2.Size = new Size(42, 20);
            label2.TabIndex = 3;
            label2.Text = "Ano :";
            // 
            // tbpRelatorio
            // 
            tbpRelatorio.ColumnCount = 1;
            tbpRelatorio.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tbpRelatorio.Controls.Add(panelAcionarRelatorio, 0, 1);
            tbpRelatorio.Controls.Add(panelRelatorio, 0, 0);
            tbpRelatorio.Dock = DockStyle.Fill;
            tbpRelatorio.Location = new Point(0, 0);
            tbpRelatorio.Margin = new Padding(3, 2, 3, 2);
            tbpRelatorio.Name = "tbpRelatorio";
            tbpRelatorio.RowCount = 2;
            tbpRelatorio.RowStyles.Add(new RowStyle(SizeType.Absolute, 135F));
            tbpRelatorio.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tbpRelatorio.Size = new Size(514, 346);
            tbpRelatorio.TabIndex = 4;
            // 
            // panelAcionarRelatorio
            // 
            panelAcionarRelatorio.Controls.Add(btnGerarRelatorio);
            panelAcionarRelatorio.Controls.Add(label1);
            panelAcionarRelatorio.Controls.Add(label2);
            panelAcionarRelatorio.Controls.Add(txtAno);
            panelAcionarRelatorio.Controls.Add(txtMes);
            panelAcionarRelatorio.Dock = DockStyle.Fill;
            panelAcionarRelatorio.Location = new Point(3, 137);
            panelAcionarRelatorio.Margin = new Padding(3, 2, 3, 2);
            panelAcionarRelatorio.Name = "panelAcionarRelatorio";
            panelAcionarRelatorio.Size = new Size(508, 207);
            panelAcionarRelatorio.TabIndex = 0;
            // 
            // btnGerarRelatorio
            // 
            btnGerarRelatorio.Anchor = AnchorStyles.Top;
            btnGerarRelatorio.BackColor = Color.DarkSlateBlue;
            btnGerarRelatorio.FlatAppearance.BorderColor = Color.MediumSlateBlue;
            btnGerarRelatorio.FlatAppearance.BorderSize = 3;
            btnGerarRelatorio.FlatStyle = FlatStyle.Flat;
            btnGerarRelatorio.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGerarRelatorio.ForeColor = Color.Lavender;
            btnGerarRelatorio.Image = (Image)resources.GetObject("btnGerarRelatorio.Image");
            btnGerarRelatorio.ImageAlign = ContentAlignment.MiddleLeft;
            btnGerarRelatorio.Location = new Point(138, 95);
            btnGerarRelatorio.Margin = new Padding(3, 2, 3, 2);
            btnGerarRelatorio.Name = "btnGerarRelatorio";
            btnGerarRelatorio.Size = new Size(231, 61);
            btnGerarRelatorio.TabIndex = 3;
            btnGerarRelatorio.Text = "Gerar Relatório";
            btnGerarRelatorio.TextAlign = ContentAlignment.MiddleRight;
            btnGerarRelatorio.UseVisualStyleBackColor = false;
            btnGerarRelatorio.Click += btnGerarRelatorio_Click;
            // 
            // panelRelatorio
            // 
            panelRelatorio.Controls.Add(lblTituloRelatorio);
            panelRelatorio.Dock = DockStyle.Fill;
            panelRelatorio.Location = new Point(3, 2);
            panelRelatorio.Margin = new Padding(3, 2, 3, 2);
            panelRelatorio.Name = "panelRelatorio";
            panelRelatorio.Size = new Size(508, 131);
            panelRelatorio.TabIndex = 1;
            // 
            // lblTituloRelatorio
            // 
            lblTituloRelatorio.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            lblTituloRelatorio.BackColor = Color.DarkSlateBlue;
            lblTituloRelatorio.Font = new Font("Franklin Gothic Demi", 23F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTituloRelatorio.ForeColor = Color.White;
            lblTituloRelatorio.Image = (Image)resources.GetObject("lblTituloRelatorio.Image");
            lblTituloRelatorio.ImageAlign = ContentAlignment.MiddleLeft;
            lblTituloRelatorio.Location = new Point(10, 40);
            lblTituloRelatorio.Name = "lblTituloRelatorio";
            lblTituloRelatorio.Size = new Size(488, 57);
            lblTituloRelatorio.TabIndex = 0;
            lblTituloRelatorio.Text = "Digite o Período Desejado:";
            lblTituloRelatorio.TextAlign = ContentAlignment.MiddleRight;
            // 
            // frmRelatorio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(514, 346);
            Controls.Add(tbpRelatorio);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmRelatorio";
            Text = "Relatório Mensal";
            tbpRelatorio.ResumeLayout(false);
            panelAcionarRelatorio.ResumeLayout(false);
            panelAcionarRelatorio.PerformLayout();
            panelRelatorio.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtMes;
        private TextBox txtAno;
        private Label label1;
        private Label label2;
        private TableLayoutPanel tbpRelatorio;
        private Panel panelAcionarRelatorio;
        private Panel panelRelatorio;
        private Label lblTituloRelatorio;
        private Button btnGerarRelatorio;
    }
}