using Microsoft.Data.SqlClient;
using SwPix.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwPix
{
    public class SwUtil
    {
        public static string LerPS(string sPS_COD)
        {
            SqlCommand cmd = new SqlCommand();
            SqlDataReader dr;
            string sSql;

            ConexaoSQL SqlCon = new ConexaoSQL();

            string sRetorno = "";
            // Pegar PS_VALOR na tabela T_PARAMENTROS DO SISTEMA
            ////////////////////////////////////////////////////////////////
            sSql = "SELECT PS_VALOR = ISNULL(PS_VALOR,'')"
                 + " FROM T_PARAMETROS_SISTEMA"
                 + $" WHERE PS_COD = '{sPS_COD}'";
            cmd.CommandText = sSql;
            cmd.Connection = SqlCon.conectar();
            dr = cmd.ExecuteReader();
            dr.Read();
            if (dr.HasRows)
            {
                sRetorno = (string)dr[0];
            }
            dr.Close();
            SqlCon.desconectar();

            return sRetorno;
            ////////////////////////////////////////////////////////////////
        }

        public static T_VENDA_PIX GetVendaPix(T_VENDA_PIX tvpix)
        {
            SqlCommand cmd = new SqlCommand();
            SqlDataReader dr;
            string sSql;

            T_VENDA_PIX vp = new T_VENDA_PIX();

            ConexaoSQL SqlCon = new ConexaoSQL();

            sSql = "SELECT * FROM T_VENDA_PIX"
                 + $" WHERE TV_COD = '{tvpix.TV_COD}'"
                 + $"   AND VA_COD = '{tvpix.VA_COD}'"
                 + $"   AND VP.SEQ = '{tvpix.VP_SEQ}'";
            cmd.CommandText = sSql;
            cmd.Connection = SqlCon.conectar();
            dr = cmd.ExecuteReader();
            dr.Read();
            if (dr.HasRows)
            {
                vp.TV_COD = (string)dr["TV_COD"];
                vp.VA_COD = (string)dr["VA_COD"];
                vp.VP_SEQ = (string)dr["VP_SEQ"];
                vp.VP_VLR = (double)dr["VP_VLR"];
                vp.PX_CHAVE = (string)dr["PX_CHAVE"];
                vp.VP_TXID = (string)dr["VP_TXID"];
                vp.VP_STATUS = (string)dr["VP_STATUS"];
            }
            dr.Close();
            SqlCon.desconectar();

            return vp;

        }

        public static void GravarVendaPix(T_VENDA_PIX tvpix)
        {
            SqlCommand cmd = new SqlCommand();
            SqlDataReader dr;
            string sSql;

            T_VENDA_PIX vp = new T_VENDA_PIX();

            ConexaoSQL SqlCon = new ConexaoSQL();

            sSql = "UPDATE T_VENDA_PIX"
                 + $" SET VP_TXID = '{tvpix.VP_TXID}'"
                 + $"    ,VP_STATUS = '{tvpix.VP_STATUS}'"
                 + $" WHERE TV_COD = '{tvpix.TV_COD}'"
                 + $"   AND VA_COD = '{tvpix.VA_COD}'"
                 + $"   AND VP.SEQ = '{tvpix.VP_SEQ}'";
            cmd.CommandText = sSql;
            cmd.Connection = SqlCon.conectar();
            dr = cmd.ExecuteReader();
            
            dr.Close();
            SqlCon.desconectar();

        }

        public static string LerSql(string sSql)
        {
            string sRet = "";

            ConexaoSQL SqlCon = new ConexaoSQL();

            using (var connection = SqlCon.conectar())
            {
                connection.Open();

                using (var cmd = new SqlCommand())
                {
                    cmd.Connection = connection;
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.CommandText = sSql;

                    var dr = cmd.ExecuteReader();

                    dr.Read();
                    if (dr.HasRows)
                    {
                        if (dr.IsDBNull(0))
                        {
                            sRet = " ";
                        }
                        else if (dr.GetFieldType(0).ToString() == "System.Int32")
                        {
                            sRet = dr.GetInt32(0).ToString();
                        }
                        else if (dr.GetFieldType(0).ToString() == "System.DateTime")
                        {
                            sRet = dr.GetDateTime(0).ToString();
                        }
                        else if (dr.GetFieldType(0).ToString() == "System.Decimal")
                        {
                            sRet = dr.GetDecimal(0).ToString();
                        }
                        else
                        {
                            sRet = dr.GetString(0).ToString();
                        }
                    }
                    dr.Close();

                }
                connection.Close();
            }
            return sRet;
        }

        public static bool PermitirAcesso(string pr_nome, string us_nome)
        {
            SqlCommand cmd = new SqlCommand();
            SqlDataReader dr;
            string sSql;
            string Retorno = "";

            //---- INSERIR NA TABELA T_PROGRAMA
            sSql = $"IF NOT EXISTS(SELECT PR_NOME FROM T_PROGRAMA WHERE PR_NOME = '{pr_nome}')"
                 + $"   INSERT T_PROGRAMA VALUES('{pr_nome}', '');"
                 + $"SELECT RETORNO = dbo.fn_PermitirAcesso('{pr_nome}','{us_nome}')";
            cmd.CommandText = sSql;
            cmd.Connection = Program.SqlConnection;
            dr = cmd.ExecuteReader();
            dr.Read();
            if (dr.HasRows)
            {
                Retorno = (string)dr[0];
            }
            dr.Close();

            if (Retorno == "S")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
