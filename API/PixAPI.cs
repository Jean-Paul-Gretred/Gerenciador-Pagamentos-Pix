using SwPix.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text;
using Newtonsoft.Json.Linq;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using Azure;

namespace SwPix.API
{
    internal class PixAPI
    {
        //// Chaves Homologação
        //public static string client_id_h = Properties.Settings.Default.client_id_h;
        //    //"eyJpZCI6IjFhNTVlM2ItYjZhZS00ZDBhLWFjOTIiLCJjb2RpZ29QdWJsaWNhZG9yIjowLCJjb2RpZ29Tb2Z0d2FyZSI6NTM5NzksInNlcXVlbmNpYWxJbnN0YWxhY2FvIjoxfQ";
        //public static string client_secret_h = Properties.Settings.Default.client_secret_h;
        ////"eyJpZCI6IjNkNDUiLCJjb2RpZ29QdWJsaWNhZG9yIjowLCJjb2RpZ29Tb2Z0d2FyZSI6NTM5NzksInNlcXVlbmNpYWxJbnN0YWxhY2FvIjoxLCJzZXF1ZW5jaWFsQ3JlZGVuY2lhbCI6MSwiYW1iaWVudGUiOiJob21vbG9nYWNhbyIsImlhdCI6MTY3NDg0NDE2NDEyOX0";
        //public static string developer_application_key_h = Properties.Settings.Default.developer_application_key_h;
        ////"051f42a12b828ab5a0fb82876b2ba990";
        //public static string client_basic = Properties.Settings.Default.client_basic;
        ////"Basic ZXlKcFpDSTZJakZoTlRWbE0ySXRZalpoWlMwMFpEQmhMV0ZqT1RJaUxDSmpiMlJwWjI5UWRXSnNhV05oWkc5eUlqb3dMQ0pqYjJScFoyOVRiMlowZDJGeVpTSTZOVE01Tnprc0luTmxjWFZsYm1OcFlXeEpibk4wWVd4aFkyRnZJam94ZlE6ZXlKcFpDSTZJak5rTkRVaUxDSmpiMlJwWjI5UWRXSnNhV05oWkc5eUlqb3dMQ0pqYjJScFoyOVRiMlowZDJGeVpTSTZOVE01Tnprc0luTmxjWFZsYm1OcFlXeEpibk4wWVd4aFkyRnZJam94TENKelpYRjFaVzVqYVdGc1EzSmxaR1Z1WTJsaGJDSTZNU3dpWVcxaWFXVnVkR1VpT2lKb2IyMXZiRzluWVdOaGJ5SXNJbWxoZENJNk1UWTNORGcwTkRFMk5ERXlPWDA=";

        //  BANCON DO BRASIL ---------------------------------------------------------------------------------------------------------------------
        public static async Task<DadosPix> GerarPix(ReqPix reqpix, string token, string txid)
        {
            if (Program.banco == "001") // BB
            {
               return await PixAPI_BB.GerarPixBB(reqpix,token, txid);
            }else if(Program.banco == "756") // Sicoob
            {
                
                return await PixAPI_Sicoob.GerarPixSicoob(reqpix, token, txid);
            
            }
            else if (Program.banco == "077") // Sicoob
            {

                return await PixAPI_Inter.GerarPixInter(reqpix, token, txid);

            }
            else
            {
                return null;
            }
        }
        public static async Task<DadosPix> RemoverPix(string token, string txid)
        {
            if (Program.banco == "001")
            {
                return await PixAPI_BB.RemoverPixBB(token,txid);
            }
            else if (Program.banco == "756")
            {
                return await PixAPI_Sicoob.RemoverPixSicoob(token,txid);

            }
            else if (Program.banco == "077") // Sicoob
            {

                return await PixAPI_Inter.RemoverPixInter(token, txid);

            }
            else
            {
                return null;
            }
        }

        public static async Task<Token> GerarToken()
        {

            if (Program.banco == "001")
            {
                return await PixAPI_BB.GerarTokenBB();
            }
            else if (Program.banco == "756")
            {
                return await PixAPI_Sicoob.GerarTokenSicoob();

            }
            else if (Program.banco == "077") // Sicoob
            {

                return await PixAPI_Inter.GerarTokenInter();

            }
            else
            {
                return null;
            }
        }
        public static async Task<DadosPixConsulta> ConsultarPix(string txid, string token)
        {
            if (Program.banco == "001")
            {
                return await PixAPI_BB.ConsultarPixBB(txid, token);
            }
            else if (Program.banco == "756")
            {
                return await PixAPI_Sicoob.ConsultarPixSicoob(txid, token);

            }
            else if (Program.banco == "077") // Sicoob
            {

                return await PixAPI_Inter.ConsultarPixInter(txid, token);

            }
            else
            {
                return null;
            }
        }
        public static async Task<DadosDevolucao> PedidoDevolucaoPix(DadosPixConsulta dt,string token, string txid)
        {
            if (Program.banco == "001") // BB
            {
                return await PixAPI_BB.PedidoDevolucaoBB(dt,token, txid);
            }
            else if (Program.banco == "756") // Sicoob
            {

                return await PixAPI_Sicoob.PedidoDevolucaoSicoob(dt, token, txid);

            }
            else if (Program.banco == "077") // Sicoob
            {

                return await PixAPI_Inter.PedidoDevolucaoInter(dt, token, txid);

            }
            else
            {
                return null;
            }
        }
        public static async Task<DadosDevolucao> ConsultarDevolucaoPix(DadosPixConsulta dt,string token, string txid)
        {
            if (Program.banco == "001") // BB
            {
                return await PixAPI_BB.ConsultarDevolucaoBB(dt,token, txid);
            }
            else if (Program.banco == "756") // Sicoob
            {

                return await PixAPI_Sicoob.ConsultarDevolucaoSicoob(dt, token, txid);

            }
            else if (Program.banco == "077") // Sicoob
            {

                return await PixAPI_Inter.ConsultarDevolucaoInter(dt, token, txid);

            }
            else
            {
                return null;
            }
        }


    }
}
