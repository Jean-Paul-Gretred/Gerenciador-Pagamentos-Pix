using Microsoft.Data.SqlClient;
using SwPix.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Windows.Forms.VisualStyles;

namespace SwPix
{
    public partial class Painel_devolucao : Form
    {
        public static ConexaoSQL Conn = new ConexaoSQL();
        static public SqlConnection SqlConnection;
        public string sSql;
        public string _sSql;
        public string sOrderBy;
        public Painel_devolucao()
        {
            InitializeComponent();
            SqlConnection = Conn.conectar();
            sSql = "SELECT T_VENDA_PIX.TV_COD"
          + ",T_VENDA_PIX.VA_COD"
          + ",VP_SEQ"
          + ",VP_VLR"
          + ",PX_CHAVE"
          + ",VP_TXID"
          + ",VP_STATUS"
          + ",VP_DAT_HORA"
          + ",T_VENDA.VE_COD"
          + ",T_VENDEDOR.VE_NOME"
          + "  FROM T_VENDA_PIX"
          +" LEFT JOIN T_VENDA ON T_VENDA_PIX.TV_COD = T_VENDA.TV_COD"
          + " AND T_VENDA_PIX.VA_COD = T_VENDA.VA_COD"
          + " LEFT JOIN T_VENDEDOR ON T_VENDA.VE_COD = T_VENDEDOR.VE_COD";
            _sSql = sSql;
            sOrderBy = "ORDER BY VP_DAT_HORA desc";
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 15);
            //dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.DefaultCellStyle.Font = new Font("Tahoma", 15);
            // Defina a altura desejada em pixels

        }
        private void Painel_devolucao_Load(object sender, EventArgs e)
        {
            statusStrip1.Items[0].Text = Program.NomeEmpresa + "   ";
            statusStrip1.Items[1].Text += "   ";
            statusStrip1.Items[2].Text = Program.Servidor_BD + "+" + Program.Nome_BD_PRODUÇÃO + "   ";
            statusStrip1.Items[3].Text = DateTime.Now.ToString("{dd / MM / yyyy}"); // MLUCIO 28 10 2019
            // MLUCIO 24 10 2022
            Form form = new FrmAcesso();
            //form.Show();
            form.ShowDialog();
            // FIM MLUCIO

            //statusStrip1.Items[3].Text = string.Format("{0:dd/MM/yy}", Convert.ToDateTime(Program.gsDataHoraServidor)) + "   ";
            //statusStrip1.Items[4].Text = "Usuario"; // 24 10 2022
            statusStrip1.Items[4].Text = Program.gsUsuario; // 24 10 2022
            bool aux = SwUtil.PermitirAcesso("Painel devolução", Program.gsUsuario);
            if (aux)
            {
               
            }
            else
            {
                MessageBox.Show("Usuário sem permissão");
                this.Close();
            }
            //statusStrip1.Items[4].Text = Program.gsUsuario;
            comboBox_sit.Items.Add("CONCLUIDA");
            comboBox_sit.Items.Add("REMOVIDA_PELO_PSP");
            comboBox_sit.Items.Add("ATIVA");
            comboBox_sit.Items.Add("REMOVIDA_PELO_USUARIO_RECEBEDOR");
            comboBox_sit.Items.Add("SEM FILTRO");
            // Adicione um manipulador de eventos para o botão "Devolução"
            dataGridView1.CellContentClick += DataGridView1_CellContentClick;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            //dataGridView1.CellPainting += dataGridView1_CellPainting;
            txt_data_ini.Text = DateTime.Now.ToShortDateString();
            txt_data_fim.Text = DateTime.Now.ToShortDateString();
            btn_pesquisar_Click(sender, e);
        }


        private void btn_pesquisar_Click(object sender, EventArgs e)
        {
            sSql = _sSql;
            if (txt_data_ini == null || txt_data_ini.Text.Length == 0)
            {
                MessageBox.Show("insira uma data de inicio!");
            }
            else if (txt_data_fim == null || txt_data_fim.Text.Length == 0)
            {
                MessageBox.Show("insira uma data de fim!");
            }
            else
            {
                try
                {
                    sSql += " WHERE VP_DAT_HORA BETWEEN '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txt_data_ini.Text))
                    + "' AND '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txt_data_fim.Text)) + " 23:59:59'";
                    if (comboBox_sit.SelectedIndex != -1 && comboBox_sit.SelectedIndex != 4)
                    {
                        sSql += " AND VP_STATUS = '" + comboBox_sit.SelectedItem.ToString() + "'";
                    }
                    this.Cursor = Cursors.WaitCursor;
                    MontaGrid(sSql, sOrderBy);
                    this.Cursor = Cursors.Default;
                }
                catch
                {
                    MessageBox.Show("Data incorreta!");

                }
            }
        }
        private void MontaGrid(string sSql, string sOrderBy)
        {
            SqlCommand cmd = new SqlCommand();
            SqlDataReader dr;

            if (sOrderBy != "")
            {
                sSql = sSql + " " + sOrderBy;
            }

            cmd.CommandText = sSql;
            cmd.Connection = Program.SqlConnection;
            dr = cmd.ExecuteReader();
            MostraGrid(dr);

            dr.Close();
        }
        public void MostraGrid(SqlDataReader dr)
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            int iColunas = dr.FieldCount;

            for (int i = 0; i < iColunas; i++)
            {
                dataGridView1.Columns.Add(dr.GetName(i).ToString(), dr.GetName(i).ToString());
                dataGridView1.Columns[i].DefaultCellStyle.BackColor = Color.LightYellow;
            }

            // Adiciona a coluna de botão "Devolução"
            
            var buttonColumn = new DataGridViewButtonColumn();
            buttonColumn.Name = "btnDevolucao";              // <<< nome fixo
            buttonColumn.HeaderText = "Comando";
            buttonColumn.Text = "Devolução";
            buttonColumn.UseColumnTextForButtonValue = true;
            buttonColumn.Width = 120;

            buttonColumn.DisplayIndex = dataGridView1.Columns.Count - 1;

            dataGridView1.Columns.Add(buttonColumn);

            Object[] oLinhaDados = new Object[iColunas];

            while (dr.Read())
            {
                try
                {
                    for (int I = 0; I < iColunas; I++)
                    {
                        if (dr.IsDBNull(I))
                        {
                            //oLinhaDados[I+1] = "";
                        }
                        else
                        {
                            oLinhaDados[I] = dr.GetValue(I);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Trate a exceção, se necessário
                }

                int rowIndex = dataGridView1.Rows.Add(oLinhaDados);
            }

            // Defina as larguras das colunas, se necessário
            dataGridView1.Columns[0].Width = 90;
            dataGridView1.Columns[1].Width = 100;
            dataGridView1.Columns[2].Width = 80;
            dataGridView1.Columns[3].Width = 110;
            dataGridView1.Columns[4].Width = 200;
            dataGridView1.Columns[5].Width = 150;
            dataGridView1.Columns[6].Width = 280;
            dataGridView1.Columns[7].Width = 170;
            dataGridView1.Columns[8].Width = 60;
            dataGridView1.Columns[9].Width = 90;
            // ... Defina as larguras para as outras colunas ...

            // A última coluna (botão "Devolução") pode ter uma largura fixa
            dataGridView1.Columns[dataGridView1.Columns.Count - 1].Width = 120;
            int alturaDesejada = 35;

            // Itere através de todas as linhas e defina a altura para cada uma delas
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Height = alturaDesejada;
            }



        }

        private async void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return; // ignora header

                var grid = (DataGridView)sender;

                // Só continua se for a coluna do botão "Devolução"
                if (grid.Columns[e.ColumnIndex] is not DataGridViewButtonColumn) return;
                if (!string.Equals(grid.Columns[e.ColumnIndex].Name, "btnDevolucao", StringComparison.Ordinal)) return;
                Program.gsUsuario = null;
                Form form = new FrmAcesso();
                //form.Show();
                form.ShowDialog();
                // FIM MLUCIO

                //statusStrip1.Items[3].Text = string.Format("{0:dd/MM/yy}", Convert.ToDateTime(Program.gsDataHoraServidor)) + "   ";
                //statusStrip1.Items[4].Text = "Usuario"; // 24 10 2022
                statusStrip1.Items[4].Text = Program.gsUsuario; // 24 10 2022
                bool aux1 = SwUtil.PermitirAcesso("Painel devolução", Program.gsUsuario);
                if (aux1)
                {

               
                DialogResult resultado = MessageBox.Show("Certeza que deseja devolver o pix?", "Confirmação", MessageBoxButtons.YesNo);
                if (resultado == DialogResult.Yes)
                {
                    bool aux = SwUtil.PermitirAcesso("Devolver Pix", Program.gsUsuario);
                    if (aux)
                    {


                        // Verifique se é a coluna do botão "Devolução" e a linha não é uma linha de cabeçalho
                        if (e.ColumnIndex == dataGridView1.Columns.Count - 1 && e.RowIndex >= 0)
                        {
                            // Verifique se a célula foi marcada como desabilitada
                            if (dataGridView1.Rows[e.RowIndex].Cells["VP_STATUS"].Value.ToString() != "CONCLUIDA")
                            {
                                // Ação desabilitada
                                MessageBox.Show("Não é possivel realizar a devolução desta venda.");
                                return;
                            }

                            Token token = new Token();
                            token = await API.PixAPI.GerarToken();
                            string tokenaux = token.access_token.ToString();
                            DadosPixConsulta dt = new DadosPixConsulta();
                            dt = await API.PixAPI.ConsultarPix(dataGridView1.Rows[e.RowIndex].Cells["VP_TXID"].Value.ToString(), tokenaux);
                            DadosDevolucao dadosDevolucao = new DadosDevolucao();
                            string id = Guid.NewGuid().ToString().Replace("-", "");
                            dadosDevolucao = await API.PixAPI.PedidoDevolucaoPix(dt, tokenaux, id);
                            Cursor.Current = Cursors.WaitCursor;
                            while (dadosDevolucao.status != "DEVOLVIDO")
                            {
                                dadosDevolucao = await API.PixAPI.ConsultarDevolucaoPix(dt, tokenaux, id);
                                await Task.Delay(2000);
                            }
                            Cursor.Current = Cursors.Default;
                            // Lógica para o clique normal do botão "Devolução"
                            UpdateTVendaPix("DEVOLVIDO", dataGridView1.Rows[e.RowIndex].Cells["TV_COD"].Value.ToString(), dataGridView1.Rows[e.RowIndex].Cells["VA_COD"].Value.ToString(), dataGridView1.Rows[e.RowIndex].Cells["VP_SEQ"].Value.ToString());
                            dataGridView1.Rows[e.RowIndex].Cells["VP_status"].Value = "DEVOLVIDO";
                            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                            row.DefaultCellStyle.BackColor = Color.IndianRed;
                            MessageBox.Show("pix Devolvido, referente a venda " + dataGridView1.Rows[e.RowIndex].Cells["VA_COD"].Value.ToString());
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Usuário sem permissão");

                    }
                }
                }
                else
                {
                    MessageBox.Show("Usuário sem permissão");
                    
                }
            }
            catch { }
        }
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Verifica se é a coluna de botão desejada e a célula está em modo de exibição

            if (dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    string columnName = dataGridView1.Columns[e.ColumnIndex].Name;
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    // Substitua "VP_STATUS" pelo nome da sua coluna VP_STATUS
                    if (columnName == "VP_STATUS")
                    {
                        // Obtém o valor do campo VP_STATUS na linha atual
                        string statusValue = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
                        // Define a cor de fundo com base no valor do campo VP_STATUS
                        if (statusValue == "CONCLUIDA")
                        {
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                        }
                        else if (statusValue == "REMOVIDA_PELO_PSP" || statusValue == "REMOVIDA_PELO_USUARIO_RECEBEDOR")
                        {
                            row.DefaultCellStyle.BackColor = Color.LightSalmon;
                        }
                        else if (statusValue == "DEVOLVIDO")
                        {
                            row.DefaultCellStyle.BackColor = Color.IndianRed;
                        }
                        else
                        {
                            // Restaura a cor de fundo padrão para outras linhas
                            row.DefaultCellStyle.BackColor = dataGridView1.DefaultCellStyle.BackColor;
                        }
                        // Adicione mais condições conforme necessário para outros valores de VP_STATUS
                    }
                }
                if (dataGridView1.Columns[e.ColumnIndex] is DataGridViewButtonColumn &&
                e.RowIndex >= 0)
                {
                    DataGridViewButtonCell buttonCell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex] as DataGridViewButtonCell;
                    //buttonCell.Style.BackColor = Color.LightYellow;
                    buttonCell.Style.Padding = new Padding(3);
                    //buttonCell.Style.BackColor = Color.LightYellow;
                    buttonCell.Style.BackColor = Color.LightYellow;



                }
            }
        }
        //private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        //{
        //    if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
        //        dataGridView1.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
        //    {
        //        e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Border);
        //        using (Pen p = new Pen(Color.Black, 5))
        //        {
        //            Rectangle bounds = e.CellBounds;
        //            bounds.Width -= 2;
        //            bounds.Height -= 2;
        //            e.Graphics.DrawEllipse(p, bounds);
        //        }

        //        e.Handled = true;
        //    }
        //}

        public static void UpdateTVendaPix(string status, string tv_cod, string va_cod, string vp_seq)
        {
            try
            {
                SqlConnection = Conn.conectar();

                // Verifica se o registro existe para decidir entre UPDATE e INSERT


                string query;


                // UPDATE
                query = "UPDATE T_VENDA_PIX SET " +
                        "VP_STATUS = @VP_STATUS " +
                        "WHERE TV_COD = @TV_COD AND VA_COD = @VA_COD AND VP_SEQ = @VP_SEQ;";


                using (SqlCommand cmd = new SqlCommand(query, SqlConnection))
                {
                    cmd.Parameters.AddWithValue("@TV_COD", tv_cod);
                    cmd.Parameters.AddWithValue("@VA_COD", va_cod);
                    cmd.Parameters.AddWithValue("@VP_SEQ", vp_seq);
                    cmd.Parameters.AddWithValue("@VP_STATUS", status);


                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine("Operação bem-sucedida.");
                    }
                    else
                    {
                        Console.WriteLine("Nenhum registro afetado.");
                    }
                }
            }
            catch (Exception e)
            {

            }
        }
        private void ENTER_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) //SendKeys.Send("{TAB}");
            {
                SendKeys.Send((e.Shift ? "+" : "") + "{TAB}");
                e.SuppressKeyPress = true;
            }


        }
        private void ENTER_KeyDown_pesquisar(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) //SendKeys.Send("{TAB}");
            {
                btn_pesquisar_Click(sender, e);
            }


        }
        private void txtDataInicio_Validating(object sender, CancelEventArgs e)
        {
            if (txt_data_ini.Text == "h" || txt_data_ini.Text == "H")
            {
                txt_data_ini.Text = DateTime.Now.ToShortDateString();

            };
            if (txt_data_ini.Text != "")
            {
                try
                {
                    DateTime dataAux = Convert.ToDateTime(txt_data_ini.Text);
                    txt_data_ini.Text = dataAux.ToShortDateString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Data Invalida - " + ex.Message, "SwErro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = true;
                }

            };

            //MessageBox.Show(string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txtDataInicio.Text)));
        }

        private void txtDataFim_Validating(object sender, CancelEventArgs e)
        {
            if (txt_data_fim.Text == "h" || txt_data_fim.Text == "H")
            {
                txt_data_fim.Text = DateTime.Now.ToShortDateString();

            };
            if (txt_data_fim.Text != "")
            {
                try
                {
                    DateTime dataAux = Convert.ToDateTime(txt_data_fim.Text);
                    txt_data_fim.Text = dataAux.ToShortDateString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Data Invalida - " + ex.Message, "SwErro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = true;
                }

            };

        }
        private void cbxSituação_Leave(object sender, EventArgs e)
        {
            btn_pesquisar_Click(sender, e);

        }





    }
}
