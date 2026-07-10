using Newtonsoft.Json;
using SwPix.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace SwPix.API
{
    internal class PixAPI_BB
    {
        public static async Task<DadosPix> GerarPixBB(ReqPix reqpix, string token, string txid)
        {
            using (var client = new HttpClient())
            {
                try
                {
                    HttpRequestMessage request;
                    HttpResponseMessage response;
                    string responsebody;
                    string URIaux = "";
                    if (Program.modelo == "Homologação")
                    {
                        URIaux = "https://api.hm.bb.com.br/pix/v2/cob/" + txid + "?gw-dev-app-key=" + Program.developer_application_key_h;
                    }
                    else
                    {
                        URIaux = "https://api.bb.com.br/pix/v2/cob/" + txid + "?gw-dev-app-key=" + Program.developer_application_key_h;
                    }
                    request = new HttpRequestMessage(HttpMethod.Put, URIaux);
                    var stringdata = JsonConvert.SerializeObject(reqpix);
                    var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");

                    request.Content = stringcontent;
                    string AuthAux = "Bearer " + token;
                    request.Headers.Add("Authorization", AuthAux);

                    response = await client.SendAsync(request);
                    if (response.IsSuccessStatusCode)
                    {
                        responsebody = await response.Content.ReadAsStringAsync();

                        DadosPix dadospix = new DadosPix();
                        dadospix = JsonConvert.DeserializeObject<DadosPix>(responsebody);
                        return dadospix;
                    }
                    else
                    {
                        return null;
                    }
                }
                catch (Exception ex)
                {
                    return null;
                }

            }
        }

        public static async Task<DadosPix> RemoverPixBB(string token, string txid)
        {
            
                using (var client = new HttpClient())
                {
                    try
                    {
                        HttpRequestMessage request;
                        HttpResponseMessage response;
                        string responsebody;
                      

                    string URIaux = "";
                    if (Program.modelo == "Homologação")
                    {
                        URIaux = "https://api.hm.bb.com.br/pix/v2/cob/" + txid + "?gw-dev-app-key=" + Program.developer_application_key_h;
                    }
                    else
                    {
                        URIaux = "https://api.bb.com.br/pix/v2/cob/" + txid + "?gw-dev-app-key=" + Program.developer_application_key_h;
                    }
                    request = new HttpRequestMessage(HttpMethod.Patch, URIaux);
                        var stringdata = "{\"status\": \"REMOVIDA_PELO_USUARIO_RECEBEDOR\"}";
                        var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");

                        request.Content = stringcontent;
                        string AuthAux = "Bearer " + token;
                        request.Headers.Add("Authorization", AuthAux);

                        response = await client.SendAsync(request);
                        if (response.IsSuccessStatusCode)
                        {
                            responsebody = await response.Content.ReadAsStringAsync();

                            DadosPix dadospix = new DadosPix();
                            dadospix = JsonConvert.DeserializeObject<DadosPix>(responsebody);
                            return dadospix;
                        }
                        else
                        {
                            return null;
                        }
                    }
                    catch (Exception ex)
                    {
                        return null;
                    }

                }           
        }

        public static async Task<Token> GerarTokenBB()
        {
            
                using (var client = new HttpClient())
                {
                    try
                    {
                        HttpRequestMessage request;
                        HttpResponseMessage response;
                        string responsebody;
                    string URIaux = "";
                    if (Program.modelo == "Homologação")
                    {
                        URIaux = "https://oauth.hm.bb.com.br/oauth/token?grant_type=client_credentials&Scope=cob.write cob.read pix.write pix.read";
                    }
                    else
                    {
                        URIaux = "https://oauth.bb.com.br/oauth/token?grant_type=client_credentials&Scope=cob.write cob.read pix.write pix.read";
                    }
                    request = new HttpRequestMessage(HttpMethod.Post, URIaux);
                        //string AuthAux = "Basic ZXlKcFpDSTZJakZoTlRWbE0ySXRZalpoWlMwMFpEQmhMV0ZqT1RJaUxDSmpiMlJwWjI5UWRXSnNhV05oWkc5eUlqb3dMQ0pqYjJScFoyOVRiMlowZDJGeVpTSTZOVE01Tnprc0luTmxjWFZsYm1OcFlXeEpibk4wWVd4aFkyRnZJam94ZlE6ZXlKcFpDSTZJak5rTkRVaUxDSmpiMlJwWjI5UWRXSnNhV05oWkc5eUlqb3dMQ0pqYjJScFoyOVRiMlowZDJGeVpTSTZOVE01Tnprc0luTmxjWFZsYm1OcFlXeEpibk4wWVd4aFkyRnZJam94TENKelpYRjFaVzVqYVdGc1EzSmxaR1Z1WTJsaGJDSTZNU3dpWVcxaWFXVnVkR1VpT2lKb2IyMXZiRzluWVdOaGJ5SXNJbWxoZENJNk1UWTNORGcwTkRFMk5ERXlPWDA=";
                        request.Headers.Add("Authorization", Program.client_basic);

                        response = await client.SendAsync(request);
                        if (response.IsSuccessStatusCode)
                        {
                            responsebody = await response.Content.ReadAsStringAsync();

                            Token token = new Token();
                            token = JsonConvert.DeserializeObject<Token>(responsebody);
                            return token;
                        }
                        else
                        {
                            return null;
                        }
                    }
                    catch (Exception ex)
                    {
                        return null;
                    }
                }            
        }


        public static async Task<DadosPixConsulta> ConsultarPixBB(string txid, string token)
        {
            
                using (var client = new HttpClient())
                {
                    try
                    {
                        HttpRequestMessage request;
                        HttpResponseMessage response;
                        string responsebody;
                    string URIaux = "";
                    if (Program.modelo == "Homologação")
                    {
                        URIaux = "https://api.hm.bb.com.br/pix/v2/cob/" + txid + "?gw-dev-app-key=" + Program.developer_application_key_h;
                    }
                    else
                    {
                        URIaux = "https://api.bb.com.br/pix/v2/cob/" + txid + "?gw-dev-app-key=" + Program.developer_application_key_h;
                    }
                    request = new HttpRequestMessage(HttpMethod.Get, URIaux);

                        string AuthAux = "Bearer " + token;
                        request.Headers.Add("Authorization", AuthAux);


                        response = await client.SendAsync(request);
                        if (response.IsSuccessStatusCode)
                        {
                       
                            responsebody = await response.Content.ReadAsStringAsync();

                            DadosPixConsulta dadospix = new DadosPixConsulta();
                            dadospix = JsonConvert.DeserializeObject<DadosPixConsulta>(responsebody);
                            return dadospix;
                        
                        }
                        else
                        {
                            return null;
                        }
                    }
                    catch (Exception ex)
                    {
                        return null;
                    }

                }            
        }
        public static async Task<DadosDevolucao> PedidoDevolucaoBB(DadosPixConsulta dt, string token, string id)
        {
            using (var client = new HttpClient())
            {
                try
                {
                    HttpRequestMessage request;
                    HttpResponseMessage response;
                    string responsebody;
                    string URIaux = "";
                    if (Program.modelo == "Homologação")
                    {
                        URIaux = "https://api.hm.bb.com.br/pix/v2/pix/" + dt.pix[0].endToEndId + "/devolucao/" + id + "?gw-dev-app-key=" + Program.developer_application_key_h;

                    }
                    else
                    {
                        URIaux = "https://api.bb.com.br/pix/v2/pix/" + dt.pix[0].endToEndId + "/devolucao/" + id + "?gw-dev-app-key=" + Program.developer_application_key_h;

                    }


                    request = new HttpRequestMessage(HttpMethod.Put, URIaux);
                    var requestData = new { valor = dt.pix[0].valor };
                    var stringdata = JsonConvert.SerializeObject(requestData);
                    var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");

                    request.Content = stringcontent;
                    string AuthAux = "Bearer " + token;
                    request.Headers.Add("Authorization", AuthAux);

                    response = await client.SendAsync(request);
                    if (response.IsSuccessStatusCode)
                    {
                        responsebody = await response.Content.ReadAsStringAsync();

                        DadosDevolucao dadospix = new DadosDevolucao();
                        dadospix = JsonConvert.DeserializeObject<DadosDevolucao>(responsebody);
                        return dadospix;

                    }
                    else
                    {
                        return null;
                    }
                }
                catch (Exception ex)
                {
                    return null;
                }

            }
        }

        public static async Task<DadosDevolucao> ConsultarDevolucaoBB(DadosPixConsulta dt,string token, string id)
        {
            using (var client = new HttpClient())
            {
                try
                {
                    HttpRequestMessage request;
                    HttpResponseMessage response;
                    string responsebody;
                    string URIaux = "";
                    if (Program.modelo == "Homologação")
                    {
                        URIaux = "https://api.hm.bb.com.br/pix/v2/pix/" + dt.pix[0].endToEndId + "/devolucao/" + id + "?gw-dev-app-key=" + Program.developer_application_key_h;

                    }
                    else
                    {
                        URIaux = "https://api.bb.com.br/pix/v2/pix/" + dt.pix[0].endToEndId + "/devolucao/" + id + "?gw-dev-app-key=" + Program.developer_application_key_h;

                    }


                    request = new HttpRequestMessage(HttpMethod.Get, URIaux);
                    var requestData = new { valor = dt.valor.original.ToString() };
                    var stringdata = JsonConvert.SerializeObject(requestData);
                    var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");

                    request.Content = stringcontent;
                    string AuthAux = "Bearer " + token;
                    request.Headers.Add("Authorization", AuthAux);

                    response = await client.SendAsync(request);
                    if (response.IsSuccessStatusCode)
                    {
                        responsebody = await response.Content.ReadAsStringAsync();

                        DadosDevolucao dadospix = new DadosDevolucao();
                        dadospix = JsonConvert.DeserializeObject<DadosDevolucao>(responsebody);
                        return dadospix;

                    }
                    else
                    {
                        return null;
                    }
                }
                catch (Exception ex)
                {
                    return null;
                }

            }
        }

    }
}
