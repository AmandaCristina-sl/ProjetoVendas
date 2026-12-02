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
            txtMes.Location = new Point(63, 67);
            txtMes.Margin = new Padding(3, 4, 3, 4);
            txtMes.Name = "txtMes";
            txtMes.PlaceholderText = "Digite o mês:";
            txtMes.Size = new Size(199, 27);
            txtMes.TabIndex = 1;
            txtMes.TextAlign = HorizontalAlignment.Center;
            // 
            // txtAno
            // 
            txtAno.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            txtAno.Location = new Point(327, 67);
            txtAno.Margin = new Padding(3, 4, 3, 4);
            txtAno.Name = "txtAno";
            txtAno.PlaceholderText = "Digite o ano:";
            txtAno.Size = new Size(199, 27);
            txtAno.TabIndex = 2;
            txtAno.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(63, 40);
            label1.Name = "label1";
            label1.Size = new Size(45, 23);
            label1.TabIndex = 3;
            label1.Text = "Mês:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label2.AutoSize = true;
            label2.Font = new Font("Franklin Gothic Medium", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(327, 40);
            label2.Name = "label2";
            label2.Size = new Size(50, 23);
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
            tbpRelatorio.Name = "tbpRelatorio";
            tbpRelatorio.RowCount = 2;
            tbpRelatorio.RowStyles.Add(new RowStyle(SizeType.Absolute, 180F));
            tbpRelatorio.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tbpRelatorio.Size = new Size(588, 462);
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
            panelAcionarRelatorio.Location = new Point(3, 183);
            panelAcionarRelatorio.Name = "panelAcionarRelatorio";
            panelAcionarRelatorio.Size = new Size(582, 276);
            panelAcionarRelatorio.TabIndex = 0;
            // 
            // btnGerarRelatorio
            // 
            btnGerarRelatorio.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            btnGerarRelatorio.BackColor = Color.DarkSlateBlue;
            btnGerarRelatorio.FlatAppearance.BorderColor = Color.MediumSlateBlue;
            btnGerarRelatorio.FlatAppearance.BorderSize = 3;
            btnGerarRelatorio.FlatStyle = FlatStyle.Flat;
            btnGerarRelatorio.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGerarRelatorio.ForeColor = Color.Lavender;
            btnGerarRelatorio.Image = (Image)resources.GetObject("btnGerarRelatorio.Image");
            btnGerarRelatorio.ImageAlign = ContentAlignment.MiddleLeft;
            btnGerarRelatorio.Location = new Point(157, 139);
            btnGerarRelatorio.Name = "btnGerarRelatorio";
            btnGerarRelatorio.Size = new Size(262, 80);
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
            panelRelatorio.Location = new Point(3, 3);
            panelRelatorio.Name = "panelRelatorio";
            panelRelatorio.Size = new Size(582, 174);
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
            lblTituloRelatorio.Location = new Point(12, 53);
            lblTituloRelatorio.Name = "lblTituloRelatorio";
            lblTituloRelatorio.Size = new Size(558, 75);
            lblTituloRelatorio.TabIndex = 0;
            lblTituloRelatorio.Text = "Digite o Período Desejado:";
            lblTituloRelatorio.TextAlign = ContentAlignment.MiddleRight;
            // 
            // frmRelatorio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(588, 462);
            Controls.Add(tbpRelatorio);
            Margin = new Padding(3, 4, 3, 4);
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