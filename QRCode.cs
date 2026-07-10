using SwPix.Models;
using Newtonsoft.Json;
using System.Threading;
using QRCoder;
using System.Drawing.Text;
using System;
using System.Windows.Forms;
using System.Globalization;
namespace SwPix
{
    public partial class QRCode : Form
    {
        //private Thread trd;
        DadosPix dadosPix = new DadosPix();
        string txid = "";
        public static string tokenaux = "";
        public T_VENDA_PIX vp = new T_VENDA_PIX();
        public static Token token = new Token();
        public QRCode(T_VENDA_PIX vp) // MLUCIO 04 11 2023
        {

            //Carregar(); // MLUCIO 04 11 2023
            this.vp = vp;
            Carregar(); // MLUCIO 04 11 2023
            InitializeComponent();

            this.KeyDown += Form_KeyDown;
            //this.FormClosing += Form1_FormClosing;
            if (Program.modelo != "Homologação")
            {
                button1.Visible = false;
                textBox1.Visible = false;
            }
            lb_venda.Text = "Venda: " + vp.TV_COD + "-" + vp.VA_COD + "(" + vp.VP_SEQ + ")\n " + Program.Class_banco.BA_NOME;
            Lb_valor.Text = "Valor: R$" + ((double)vp.VP_VLR).ToString("F2");
        }


        private async void Carregar()
        {
            ReqPix reqPix = null;
            
                reqPix = new ReqPix()
                {
                    calendario = new ReqPix.Calendario() { expiracao = 3600 },
                    //devedor = new ReqPix.Devedor() { cpf = "11979116695", nome = "Jean Paul" },

                    //valor = new ReqPix.Valor() { original = Program.valorPix }, // MLUCIO 04 11 2023
                    valor = new ReqPix.Valor() { original = ((double)vp.VP_VLR).ToString("F2").Replace(",", "."), modalidadeAlteracao = 0 }, // MLUCIO 04 11 2023

                    //chave = Properties.Settings.Default.ChavePix, // MLUCIO 04 11 2023
                    chave = vp.PX_CHAVE, // MLUCIO 04 11 2023

                    solicitacaoPagador = "Cobrança dos serviços prestados."
                };

            
            //Token token = new Token();
            token = await API.PixAPI.GerarToken();
            await Task.Delay(500);
            if (token == null)
            {
                await Task.Delay(10000);
                token = await API.PixAPI.GerarToken();
            }
            await Task.Delay(500);
            if (token != null)
            {
                
                    if (Program.Log == true)
                    {
                        DateTime dt = DateTime.Now;
                        string Log = "Venda: " + vp.TV_COD + "-" + vp.VA_COD + "(" + vp.VP_SEQ + ") ----------------- " + "Token gerado com sucesso!";
                    try
                    {
                        Program.InserirLog(dt, Log);
                    }
                    catch (Exception ex){
                        MessageBox.Show("Erro 7 - Inserir Log token " + ex.Message);
                    }
                    }
                

                tokenaux = token.access_token.ToString();
                vp.VP_TXID = vp.GerarTXID();

                dadosPix = await API.PixAPI.GerarPix(reqPix, tokenaux, vp.VP_TXID);

                if(dadosPix == null)
                {
                    if (Program.Log == true)
                    {
                        DateTime dt = DateTime.Now;
                        string Log = "Venda: " + vp.TV_COD + "-" + vp.VA_COD + "(" + vp.VP_SEQ + ") ----------------- " + " Erro na 1ª tentativa de gerar o pix.";
                        try
                        {
                            Program.InserirLog(dt, Log);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    await Task.Delay(1000);
                    token = new Token();
                    token = await API.PixAPI.GerarToken();
                    tokenaux = token.access_token.ToString();
                    vp.VP_TXID = vp.GerarTXID();
                    dadosPix = await API.PixAPI.GerarPix(reqPix, tokenaux, vp.VP_TXID);
                    if (dadosPix == null)
                    {
                        if (Program.Log == true)
                        {
                            DateTime dt = DateTime.Now;
                            string Log = "Venda: " + vp.TV_COD + "-" + vp.VA_COD + "(" + vp.VP_SEQ + ") ----------------- " + " Erro na 2ª tentativa de gerar o pix. ";
                            try
                            {
                                Program.InserirLog(dt, Log);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }
                        }
                    }
                    else
                    {
                        if (Program.Log == true)
                        {
                            DateTime dt = DateTime.Now;
                            string Log = "Venda: " + vp.TV_COD + "-" + vp.VA_COD + "(" + vp.VP_SEQ + ") ----------------- " + "2ª tentativa gerar pix, pix gerado com sucesso! ";
                            try
                            {
                                Program.InserirLog(dt, Log);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }
                        }
                    }
                }
                else
                {
                    if (Program.Log == true)
                    {
                        DateTime dt = DateTime.Now;
                        string Log = "Venda: " + vp.TV_COD + "-" + vp.VA_COD + "(" + vp.VP_SEQ + ") ----------------- " + "1ª tentativa gerar pix, pix gerado com sucesso! ";
                        try
                        {
                            Program.InserirLog(dt, Log);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                vp.VP_STATUS = dadosPix.status;
                vp.VP_DAT_HORA = DateTime.Now;
                try
                {
                    Program.InserirTVendaPix(vp);
                }
                catch(Exception ex)
                {
                    Program.InserirTVendaPix(vp);
                }
                txid = dadosPix.txid;
                if (Program.banco == "756")
                {
                    QRCodeGenerator qr = new QRCodeGenerator();
                    QRCodeData data = qr.CreateQrCode(dadosPix.brcode, QRCodeGenerator.ECCLevel.Q);
                    QRCoder.QRCode code = new QRCoder.QRCode(data);

                    PictureQrcode.Image = code.GetGraphic(4);
                }
                else if(Program.banco == "077")
                {
                    QRCodeGenerator qr = new QRCodeGenerator();
                    QRCodeData data = qr.CreateQrCode(dadosPix.pixCopiaECola, QRCodeGenerator.ECCLevel.Q);
                    QRCoder.QRCode code = new QRCoder.QRCode(data);

                    PictureQrcode.Image = code.GetGraphic(4);
                }
                else {
                    QRCodeGenerator qr = new QRCodeGenerator();
                    QRCodeData data = qr.CreateQrCode(dadosPix.brcode, QRCodeGenerator.ECCLevel.Q);
                    QRCoder.QRCode code = new QRCoder.QRCode(data);

                    PictureQrcode.Image = code.GetGraphic(4);
                }


                async void ThreadTask()
                {
                    bool shouldBreak = false;
                    DadosPixConsulta dadosPixConsulta = new DadosPixConsulta();
                    try
                    {
                        int aux = 0;
                        while (!shouldBreak)
                        {
                            
                            await Task.Delay(5000);
                            if (aux == 50)
                            {
                                token = new Token();
                                token = await API.PixAPI.GerarToken();
                                tokenaux = token.access_token.ToString();
                                aux = 0;
                            }
                            if (token != null)
                            {

                                
                                dadosPixConsulta = await API.PixAPI.ConsultarPix(txid, tokenaux);
                                if (dadosPixConsulta != null){
                                    if (Program.Log == true)
                                    {
                                        DateTime dt = DateTime.Now;
                                        string Log = "Venda: " + vp.TV_COD + "-" + vp.VA_COD + "(" + vp.VP_SEQ + ") ----------------- " + "Tentativa de verificação de pagamento ";
                                        try
                                        {
                                            Program.InserirLog(dt, Log);
                                        }
                                        catch (Exception ex)
                                        {
                                            MessageBox.Show(ex.Message);
                                        }
                                    }
                                }
                                else
                                {
                                    if (Program.Log == true)
                                    {
                                        DateTime dt = DateTime.Now;
                                        string Log = "Venda: " + vp.TV_COD + "-" + vp.VA_COD + "(" + vp.VP_SEQ + ") ----------------- " + "Erro na tentativa de verificação de pagamento ";
                                        try
                                        {
                                            Program.InserirLog(dt, Log);
                                        }
                                        catch (Exception ex)
                                        {
                                            MessageBox.Show(ex.Message);
                                        }
                                    }
                                }
                                this.Invoke((MethodInvoker)delegate
                                {
                                    if (dadosPixConsulta.status == "CONCLUIDA" && dadosPixConsulta.pix[0].valor.ToString() == ((double)vp.VP_VLR).ToString("F2").Replace(",", "."))
                                    {
                                        if (Program.Log == true)
                                        {
                                            DateTime dt = DateTime.Now;
                                            string Log = "Venda: " + vp.TV_COD + "-" + vp.VA_COD + "(" + vp.VP_SEQ + ") ----------------- " + "Pagamento confirmado, Venda realizada. ";
                                            try
                                            {
                                                Program.InserirLog(dt, Log);
                                            }
                                            catch (Exception ex)
                                            {
                                                MessageBox.Show(ex.Message);
                                            }
                                        }
                                        vp.VP_DAT_HORA = DateTime.Now;
                                        vp.VP_STATUS = dadosPixConsulta.status;
                                        try
                                        {
                                            Program.InserirTVendaPix(vp);
                                            string msg = "Pix Pago com sucesso";
                                            ReceberMensagem(msg);
                                            shouldBreak = true;
                                            this.Close();
                                        }
                                        catch (Exception ex)
                                        {
                                            Program.InserirTVendaPix(vp);
                                            string msg = "Pix Pago com sucesso";
                                            ReceberMensagem(msg);
                                            shouldBreak = true;
                                            this.Close();
                                        }
                                        
                                    }
                                    //else if (dadosPixConsulta.status == "CONCLUIDA" && dadosPixConsulta.pix[0].valor.ToString() != ((double)vp.VP_VLR).ToString("F2").Replace(",", "."))
                                    //{
                                    //    vp.VP_STATUS = dadosPixConsulta.status;
                                    //    string aux = dadosPixConsulta.pix[0].valor.Replace(",", ".");
                                    //    vp.VP_VLR = double.Parse(aux, CultureInfo.GetCultureInfo("en-US"));
                                    //    Program.InserirTVendaPix(vp);
                                    //    MessageBox.Show("Valor diferente do esperado! Valor pago: " + dadosPixConsulta.pix[0].valor);
                                    //    string msg = "Pix Pago com sucesso";
                                    //    ReceberMensagem(msg);
                                    //    shouldBreak = true;
                                    //    this.Close();
                                    //}
                                });

                               
                            }
                            aux++;
                        }
                    }
                    catch (Exception ex) { }
                }
                Thread trd = new Thread(new ThreadStart(ThreadTask));
                trd.IsBackground = true;
                trd.Start();
            }
            else
            {
                MessageBox.Show("erro ao gerar token");
                if (Program.Log == true)
                {
                    DateTime dt = DateTime.Now;
                    string Log = "Venda: " + vp.TV_COD + "-" + vp.VA_COD + "(" + vp.VP_SEQ + ") ----------------- " + "Erro ao gerar token. ";
                    try
                    {
                        Program.InserirLog(dt, Log);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }

        }
        delegate void ReceberMensagemCallback(string msg);
        void ReceberMensagem(string msg)
        {
            if (InvokeRequired)
            {
                ReceberMensagemCallback callback = ReceberMensagem;
                Invoke(callback, msg);
            }
            else
            {

                label2.Text = msg;

            }
        }
        private async void Form_KeyDown(object sender, KeyEventArgs e)
        {
            // Verifique se a tecla "Esc" foi pressionada.
            if (e.KeyCode == Keys.Escape)
            {               
                
                    tokenaux = token.access_token.ToString();
                    DadosPixConsulta dadosPixConsulta = new DadosPixConsulta();
                    dadosPixConsulta = await API.PixAPI.ConsultarPix(txid, tokenaux);
                    if (dadosPixConsulta != null)
                    {
                        if (dadosPixConsulta.status == "CONCLUIDA")
                        {
                            vp.VP_STATUS = dadosPixConsulta.status;
                            vp.VP_DAT_HORA = DateTime.Now;
                            try
                            {
                                Program.InserirTVendaPix(vp);
                            }
                            catch (Exception ex)
                            {
                            MessageBox.Show(ex.Message);
                        }
                            this.Close();
                        }
                        else
                        {
                            dadosPix = await API.PixAPI.RemoverPix(tokenaux, txid);
                            vp.VP_STATUS = dadosPix.status;
                            vp.VP_DAT_HORA = DateTime.Now;
                            Program.RemoverTVendaPix(vp);
                            vp.VP_SEQ = vp.VP_SEQ + "R";
                            try
                            {
                                Program.InserirTVendaPix(vp);
                            }
                            catch (Exception ex)
                            {
                            MessageBox.Show(ex.Message);
                        }
                            if (Program.Log == true)
                            {
                                DateTime dt = DateTime.Now;
                                string Log = "Venda: " + vp.TV_COD + "-" + vp.VA_COD + "(" + vp.VP_SEQ + ") ----------------- " + "Venda finalizada sem pagamento ";
                                try
                                {
                                    Program.InserirLog(dt, Log);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message);
                                }
                            }
                            this.Close();
                        }
                    }
                    else
                    {
                        Token token = new Token();
                        token = await API.PixAPI.GerarToken();
                    tokenaux = token.access_token.ToString();
                     dadosPixConsulta = new DadosPixConsulta();
                    dadosPixConsulta = await API.PixAPI.ConsultarPix(txid, tokenaux);                    
                        if (dadosPixConsulta.status == "CONCLUIDA")
                        {
                            vp.VP_STATUS = dadosPixConsulta.status;
                            vp.VP_DAT_HORA = DateTime.Now;
                            try
                            {
                                Program.InserirTVendaPix(vp);
                            }
                            catch (Exception ex)
                            {
                            MessageBox.Show(ex.Message);
                        }
                            this.Close();
                        }
                        else
                        {
                            dadosPix = await API.PixAPI.RemoverPix(tokenaux, txid);
                            vp.VP_STATUS = dadosPix.status;
                            vp.VP_DAT_HORA = DateTime.Now;
                            Program.RemoverTVendaPix(vp);
                            vp.VP_SEQ = vp.VP_SEQ + "R";
                            try
                            {
                                Program.InserirTVendaPix(vp);
                            }
                            catch (Exception ex)
                            {
                            MessageBox.Show(ex.Message);
                        }
                            if (Program.Log == true)
                            {
                                DateTime dt = DateTime.Now;
                                string Log = "Venda: " + vp.TV_COD + "-" + vp.VA_COD + "(" + vp.VP_SEQ + ") ----------------- " + "Venda finalizada sem pagamento ";
                                try
                                {
                                    Program.InserirLog(dt, Log);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message);
                                }
                            }
                            this.Close();
                        }
                    }
                

            }
        }
        //private async void Form1_FormClosing(object sender, FormClosingEventArgs e)
        //{
        //    //Token token = new Token();
        //    //token = await API.PixAPI.GerarTokenBB();
        //    //dadosPix = await API.PixAPI.ConsultarPixBB(txid, token);
        //    //if (dadosPix.status == "CONCLUIDA")
        //    //{
        //    //    vp.VP_STATUS = dadosPix.status;
        //    //    Program.InserirTVendaPix(vp);
        //    //    this.Close();
        //    //}
        //    //else
        //    //{
        //    //    dadosPix = await API.PixAPI.RemoverPixBB(token, txid);
        //        vp.VP_STATUS = "REMOVIDA_PELO_USUARIO_RECEBEDOR";
        //        Program.RemoverTVendaPix(vp);
        //        vp.VP_SEQ = vp.VP_SEQ + "R";
        //        Program.InserirTVendaPix(vp);


        //   // }
        //}

        //private async void button1_Click(object sender, EventArgs e)
        //{
        //    vp.VP_STATUS = "CONCLUIDA";
        //    Program.InserirTVendaPix(vp);
        //    string msg = "Pix Pago com sucesso";
        //    ReceberMensagem(msg);
        //    await Task.Delay(2000);
        //    this.Close();
        //}
    }
}