using QRCoder;
using SwPix.Models;
using System.Security.Cryptography.X509Certificates;
using Newtonsoft.Json;
using System.Threading;
using System.Drawing.Text;
using Microsoft.Data.SqlClient;
using System.Runtime.Intrinsics.X86;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Security.Policy;
using System.Windows.Forms;

namespace SwPix
{
    public static class Program
    {
        public static string valorPix;
        public static string client_basic;
        public static string developer_application_key_h;
        public static string Nome_BD_PRODUÇÃO;
        public static string Usuario_BD;
        public static string Senha_BD;
        public static string Servidor_BD;
        public static string client_id;
        public static string caminho_certificado;
        public static string banco;
        public static string cc_num;
        public static string NomeEmpresa;        
        static public string gsUsuario;
        public static ConexaoSQL Conn = new ConexaoSQL();
        static public SqlConnection SqlConnection;
        static public string certificadoCaminho;
        static public string certificadoSenha;
        static public string client_id_Prod;
        static public string client_secret_Prod;
        public static Banco Class_banco = new Banco();
        public static string token_sicoob;
        public static string modelo = Properties.Settings1.Default.Modelo;
        public static bool Log = false;
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        public static void Main(string[] args)
        {
            T_VENDA_PIX vp = new T_VENDA_PIX();

            //Banco do Brasil
            //Url BB    (homologaçao) https://api.hm.bb.com.br/pix/v2 || (produçao) https://api.bb.com.br/pix/v2 
            developer_application_key_h = "75c4d8e04a8c20c64fc449d05afc62f6";
            client_basic = "Basic ZXlKcFpDSTZJbVJoTldabFpXUXROeUlzSW1OdlpHbG5iMUIxWW14cFkyRmtiM0lpT2pBc0ltTnZaR2xuYjFOdlpuUjNZWEpsSWpvM05EZzROaXdpYzJWeGRXVnVZMmxoYkVsdWMzUmhiR0ZqWVc4aU9qRjk6ZXlKcFpDSTZJbUpqWkRnM09EVXRNR0V6T1MwMFl6SXdMV0U1WlRrdFpHTWlMQ0pqYjJScFoyOVFkV0pzYVdOaFpHOXlJam93TENKamIyUnBaMjlUYjJaMGQyRnlaU0k2TnpRNE9EWXNJbk5sY1hWbGJtTnBZV3hKYm5OMFlXeGhZMkZ2SWpveExDSnpaWEYxWlc1amFXRnNRM0psWkdWdVkybGhiQ0k2TVN3aVlXMWlhV1Z1ZEdVaU9pSm9iMjF2Ykc5bllXTmhieUlzSW1saGRDSTZNVFk1TlRjME56STBOalE1TUgw";

            //Sicoob
            //url sicoob (homologação) https://sandbox.sicoob.com.br/sicoob/sandbox/pix/api/v2 || (produçao) https://api.sicoob.com.br/pix/api/v2
            client_id = "9b5e603e428cc477a2841e2683c92d21";
            token_sicoob = "Bearer 1301865f-c6bc-38f3-9f49-666dbcfc59c3";

            certificadoCaminho = Properties.Settings1.Default.CaminhoCertificado;
                //@"C:\Users\Jean\Desktop\cert\bin\cert\nomeCertificado.p12";
            certificadoSenha = Properties.Settings1.Default.SenhaCertificado;
            client_id_Prod = Properties.Settings1.Default.Client_id;
            client_secret_Prod = Properties.Settings1.Default.Client_secret;
            
            if (args.Length == 0)
            {//Argumentos            
                Servidor_BD = Properties.Settings1.Default.Servidor_BD;

                Nome_BD_PRODUÇÃO = Properties.Settings1.Default.Nome_BD_PRODUÇÃO;

                Usuario_BD = "sa";

                Senha_BD = "";

                vp.TV_COD = "1";

                vp.VA_COD = "4";

                vp.VP_SEQ = "1";

                vp.VP_VLR = 0.02;
                if (modelo == "Homologação")
                {
                    vp.PX_CHAVE = "17171430000178";
                    //"9e881f18-cc66-4fc7-8f2c-a795dbb2bfc1";
                }else
                {
                    vp.PX_CHAVE = Properties.Settings1.Default.PX_CHAVE;
                }


            }
            else
            {


                //Argumentos            
                Servidor_BD =//"sw10\\SQL2019";
                args[0];
                Nome_BD_PRODUÇÃO = //"BSIG2";
                args[1];
                Usuario_BD = //"sa";
                args[2];
                Senha_BD = //"";
                args[3];
                vp.TV_COD = //"1";
                args[4];
                vp.VA_COD = //"3";
                args[5];
                vp.VP_SEQ = //"1";
                args[6];
                vp.VP_VLR = //10; 
                Convert.ToDouble(args[7]);
                vp.PX_CHAVE = //"9e881f18-cc66-4fc7-8f2c-a795dbb2bfc1";
                args[8];
            }
            // FIM MLUCIO
            
            ConexaoSQL.stringCon = "server=" + Servidor_BD + "; Database=" + Nome_BD_PRODUÇÃO + "; User ID=" + Usuario_BD + "; pwd=" + Senha_BD + "; Encrypt=False";
            ConexaoSQL.con.ConnectionString = ConexaoSQL.stringCon;
            Class_banco = PegarBanco(vp.PX_CHAVE);
            banco = Class_banco.BA_COD;
            cc_num = Pegar_CC_Num(vp.PX_CHAVE);
            if (args.Length > 0)
            {
                vp.VP_DAT_HORA = DateTime.Now;
                InserirTVendaPix(vp);
            }
            /////////////////////////////////////////////////////////////////////////////////////////////////            
            string sSql = "";
            SqlConnection = Conn.conectar();
            SqlCommand cmd = new SqlCommand();
            SqlDataReader dr;

            // Pegar PS = Nome da empresa cliente
            ////////////////////////////////////////////////////////////////
            sSql = "SELECT PS_VALOR = ISNULL(PS_VALOR,'')";
            sSql += " FROM T_PARAMETROS_SISTEMA";
            sSql += " WHERE PS_COD = '997'";
            cmd.CommandText = sSql;
            cmd.Connection = SqlConnection;
            dr = cmd.ExecuteReader();
            dr.Read();
            NomeEmpresa = (string)dr[0];
            dr.Close();
            
            string tabela = "T_TESTE_PIX";
            if (TabelaExiste(tabela))
            {
                Log = true;
            }
            else
            {
                Log = false;
            }

            //////////////////////////////////////////////////////////////////////////////////////
            ApplicationConfiguration.Initialize();
            if (args.Length == 0)
            {
                Application.Run(new Painel_devolucao());
            }
            else
            {

                //Application.Run(new Form1()); // MLUCIO 04 11 2023
                Application.Run(new QRCode(vp)); // MLUCIO 04 11 2023
            
            }
        }
        static bool TabelaExiste( string tabela)
        {
            try
            {
                string connectionString = "server=" + Servidor_BD + "; Database=" + Nome_BD_PRODUÇÃO + "; User ID=" + Usuario_BD + "; pwd=" + Senha_BD + "; Encrypt=False";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand($"SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = '{tabela}'", connection);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Erro 1 - verifica se tabela existe " + ex.Message);
                return false;
            }
        }
        public static void InserirLog( DateTime data, string descricao)
        {
            try
            {
                string connectionString = "server=" + Servidor_BD + "; Database=" + Nome_BD_PRODUÇÃO + "; User ID=" + Usuario_BD + "; pwd=" + Senha_BD + "; Encrypt=False";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand($"INSERT INTO T_TESTE_PIX ([Data], [Desc]) VALUES (@Data, @Descricao)", connection);
                    command.Parameters.AddWithValue("@Data", data);
                    command.Parameters.AddWithValue("@Descricao", descricao);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Erro 2 - inserir log " + ex.Message);
            }
        }
        public static void InserirTVendaPix(T_VENDA_PIX vendaPix)
        {
            try
            {
                string connectionString = "server=" + Servidor_BD + "; Database=" + Nome_BD_PRODUÇÃO + "; User ID=" + Usuario_BD + "; pwd=" + Senha_BD + "; Encrypt=False";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    // Verifica se o registro existe para decidir entre UPDATE e INSERT
                    bool registroExiste = VerificarRegistroExistente(vendaPix);

                    string query;

                    if (registroExiste)
                    {
                        // UPDATE
                        query = "UPDATE T_VENDA_PIX SET " +
                                "VP_VLR = @VP_VLR, " +
                                "PX_CHAVE = @PX_CHAVE, " +
                                "VP_TXID = @VP_TXID, " +
                                "VP_STATUS = @VP_STATUS, " +
                                "VP_DAT_HORA = @VP_DAT_HORA " +
                                "WHERE TV_COD = @TV_COD AND VA_COD = @VA_COD AND VP_SEQ = @VP_SEQ;";
                    }
                    else
                    {
                        // INSERT
                        query = "INSERT INTO T_VENDA_PIX (TV_COD, VA_COD, VP_SEQ, VP_VLR, PX_CHAVE, VP_TXID, VP_STATUS, VP_DAT_HORA) " +
                                "VALUES (@TV_COD, @VA_COD, @VP_SEQ, @VP_VLR, @PX_CHAVE, @VP_TXID, @VP_STATUS, @VP_DAT_HORA);";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@TV_COD", vendaPix.TV_COD);
                        cmd.Parameters.AddWithValue("@VA_COD", vendaPix.VA_COD);
                        cmd.Parameters.AddWithValue("@VP_SEQ", vendaPix.VP_SEQ);
                        cmd.Parameters.AddWithValue("@VP_VLR", vendaPix.VP_VLR ?? (object)DBNull.Value); // Lida com valores nulos
                        cmd.Parameters.AddWithValue("@PX_CHAVE", vendaPix.PX_CHAVE ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@VP_TXID", vendaPix.VP_TXID ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@VP_STATUS", vendaPix.VP_STATUS ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@VP_DAT_HORA", vendaPix.VP_DAT_HORA ?? (object)DBNull.Value);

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
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro 3 - inserir ou update T_VENDA_PIX " + ex.Message);
            }
        }

        private static bool VerificarRegistroExistente(T_VENDA_PIX vendaPix)
        {
            try
            {
                string connectionString = "server=" + Servidor_BD + "; Database=" + Nome_BD_PRODUÇÃO + "; User ID=" + Usuario_BD + "; pwd=" + Senha_BD + "; Encrypt=False";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT 1 FROM T_VENDA_PIX WHERE TV_COD = @TV_COD AND VA_COD = @VA_COD AND VP_SEQ = @VP_SEQ;";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@TV_COD", vendaPix.TV_COD);
                        cmd.Parameters.AddWithValue("@VA_COD", vendaPix.VA_COD);
                        cmd.Parameters.AddWithValue("@VP_SEQ", vendaPix.VP_SEQ);

                        object result = cmd.ExecuteScalar();

                        return result != null;
                    }

                }
                }
            catch (Exception ex)
            {
                MessageBox.Show("Erro 4 - Verifica T_VENDA_PIX ja existe " + ex.Message);
                return false;
            }
        }
        public static void RemoverTVendaPix(T_VENDA_PIX vendaPix)
        {
            try
            {
                string connectionString = "server=" + Servidor_BD + "; Database=" + Nome_BD_PRODUÇÃO + "; User ID=" + Usuario_BD + "; pwd=" + Senha_BD + "; Encrypt=False";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "DELETE FROM T_VENDA_PIX WHERE TV_COD = @TV_COD AND VA_COD = @VA_COD AND VP_SEQ = @VP_SEQ;";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@TV_COD", vendaPix.TV_COD);
                        cmd.Parameters.AddWithValue("@VA_COD", vendaPix.VA_COD);
                        cmd.Parameters.AddWithValue("@VP_SEQ", vendaPix.VP_SEQ);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Console.WriteLine("Remoção bem-sucedida.");
                        }
                        else
                        {
                            Console.WriteLine("Nenhum registro removido. Verifique as chaves fornecidas.");
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Erro 5 - Remover T_VENDA_PIX " + ex.Message);
            }
        }
        public static string Pegar_CC_Num(string pxChave)
        {
            try
            {
                string connectionString = "server=" + Servidor_BD + "; Database=" + Nome_BD_PRODUÇÃO + "; User ID=" + Usuario_BD + "; pwd=" + Senha_BD + "; Encrypt=False";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Consulta SQL para obter o CC_NUMERO com base na PX_CHAVE
                    var query = "SELECT CC_NUMERO FROM T_PIX WHERE PX_CHAVE = @pxChave";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@pxChave", pxChave);

                        var ccNumero = command.ExecuteScalar(); // Obtém o primeiro valor da consulta

                        if (ccNumero != null)
                        {
                            return ccNumero.ToString();
                        }
                        else
                        {
                            return "Valor não encontrado para a PX_CHAVE informada.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return $"Erro ao obter o CC_NUMERO: {ex.Message}";
            }
        }
        public static Banco PegarBanco(string valorPX_CHAVE)
        {
            try
            {
                string connectionString = "server=" + Servidor_BD + "; Database=" + Nome_BD_PRODUÇÃO + "; User ID=" + Usuario_BD + "; pwd=" + Senha_BD + "; Encrypt=False";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT B.* " +
                                   "FROM T_PIX AS P " +
                                   "INNER JOIN T_CONTA_CORRENTE AS C ON P.CC_NUMERO = C.CC_NUMERO " +
                                   "INNER JOIN T_BANCO AS B ON C.BA_COD = B.BA_COD " +
                                   "WHERE PX_CHAVE = @PX_CHAVE";

                    // Criar e configurar o comando SQL
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Adicionar parâmetro PX_CHAVE à consulta
                        command.Parameters.AddWithValue("@PX_CHAVE", valorPX_CHAVE);

                        // Lista para armazenar os resultados da consulta
                        List<Banco> bancos = new List<Banco>();

                        // Executar a consulta
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // Ler os resultados e preencher a lista de bancos
                            while (reader.Read())
                            {
                                Banco banco = new Banco
                                {
                                    BA_COD = reader["BA_COD"].ToString(),
                                    BA_NOME = reader["BA_NOME"].ToString(),
                                    BA_NOM_REL_FC = reader["BA_NOM_REL_FC"].ToString()
                                };

                                bancos.Add(banco);
                            }
                        }

                        // Verificar se há resultados na lista e retornar o primeiro banco
                        if (bancos.Count > 0)
                        {
                            return bancos[0];
                        }

                        // Se não houver resultados, retornar null ou lançar uma exceção, dependendo do seu caso
                        return null;
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Erro 6 - Pegar banco " + ex.Message);
                return null;
            }
            
        }



    }
}