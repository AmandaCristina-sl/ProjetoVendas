using ProjetoVenda.controle;
using ProjetoVenda.modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoVenda.formulario
{
    public partial class frmRelatorio : Form
    {

        private VendaControle vendaControle;
        private Relatorio relatorio;

        public frmRelatorio()
        {
            InitializeComponent();
            vendaControle = new VendaControle();
            relatorio = new Relatorio();
        }

        private void btnGerarRelatorio_Click(object sender, EventArgs e)
        {
            int mes = Convert.ToInt32(this.txtMes.Text);
            int ano = Convert.ToInt32(this.txtAno.Text);

            try
            {
                List<Venda> listaDesejada = vendaControle.listarVendaMes(mes, ano);
                var documento = relatorio.gerarRelatoioMensal(listaDesejada);
                relatorio.salvarPdf(documento);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data Inválida, Digite uma Data Válida!");
            }

        }
    }
}
