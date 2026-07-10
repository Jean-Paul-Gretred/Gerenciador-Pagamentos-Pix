using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using System.Data.SqlClient;
namespace SwPix
{
    public class ConexaoSQL
    {
        public static SqlConnection con = new SqlConnection();
        public string gsServidorBD = "";
        public string gsNomeBD = "";
        public string gsUsuarioBD = "";
        public string gsSenhaBD = "";
        static public string stringCon;

        public ConexaoSQL()
        {
            
        }
        public SqlConnection conectar()
        {
            try
            {

                if (con.State == System.Data.ConnectionState.Closed)
                {
                    con.Open();
                }
                return con;
            }
            catch (Exception ex) { return null; }
        }
        public void desconectar()
        {
            if (con.State == System.Data.ConnectionState.Open)
            {
                con.Close();
            }
        }
    }
}
