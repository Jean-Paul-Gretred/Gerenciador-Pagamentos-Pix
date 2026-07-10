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
    internal class PixAPI_Sicoob
    {
        public static async Task<DadosPix> GerarPixSicoob(ReqPix reqpix, string token, string txid)
        {
            
            if (Program.modelo == "Homologação")
            {
                using (var client = new HttpClient())
                {
                    try
                    {
                        HttpRequestMessage request;
                        HttpResponseMessage response;
                        string responsebody;

                        string URIaux = "";
                        string AuthAux = "";
                        string client_id = "";

                        URIaux = "https://sandbox.sicoob.com.br/sicoob/sandbox/pix/api/v2/cob/" + txid;
                        AuthAux = Program.token_sicoob;
                        client_id = Program.client_id;


                        



                        request = new HttpRequestMessage(HttpMethod.Put, URIaux);
                        var stringdata = JsonConvert.SerializeObject(reqpix);
                        var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");
                        request.Content = stringcontent;

                        request.Headers.Add("Authorization", AuthAux);

                        request.Headers.Add("client_id", client_id);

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
                            MessageBox.Show("erro ao gerar Pix");
                            return null;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("erro ao gerar Pix");
                        return null;
                    }

                }
            }
            else {
                using (var handler = new HttpClientHandler())
                {
                    // Certificado do cliente (substitua o caminho e a senha conforme necessário)
                    handler.ClientCertificates.Add(new X509Certificate2(Program.certificadoCaminho, Program.certificadoSenha));

                    using (var client = new HttpClient(handler))
                    {
                        try
                        {
                            HttpRequestMessage request;
                            HttpResponseMessage response;
                            string responsebody;

                            string URIaux = "";
                            string AuthAux = "";
                            string client_id = "";

                            
                        
                    
                            URIaux = "https://api.sicoob.com.br/pix/api/v2/cob/" + txid;
                            AuthAux = "Bearer " + token;
                            client_id = Program.client_id_Prod;



                            request = new HttpRequestMessage(HttpMethod.Put, URIaux);
                        var stringdata = JsonConvert.SerializeObject(reqpix);
                        var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");
                        request.Content = stringcontent;

                        request.Headers.Add("Authorization", AuthAux);

                        request.Headers.Add("client_id", client_id);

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
                                MessageBox.Show("erro ao gerar Pix Código: "+response.StatusCode.ToString());

                                return null;
                        }
                    }
                catch (Exception ex)
                        {
                            MessageBox.Show("erro ao gerar Pix Erro: "+ex.Message);

                            return null;
                    }

                }
            }
        }
        }

        public static async Task<DadosPix> RemoverPixSicoob(string token, string txid)
        {
            if (Program.modelo == "Homologação")
            {

                using (var client = new HttpClient())
                {
                    try
                    {
                        HttpRequestMessage request;
                        HttpResponseMessage response;
                        string responsebody;
                        string URIaux = "";
                        string AuthAux = "";
                        string client_id = "";

                        URIaux = "https://sandbox.sicoob.com.br/sicoob/sandbox/pix/api/v2/cob/" + txid;
                        AuthAux = Program.token_sicoob;
                        client_id = Program.client_id;

                        


                        request = new HttpRequestMessage(HttpMethod.Patch, URIaux);
                        var stringdata = "{\"status\": \"REMOVIDA_PELO_USUARIO_RECEBEDOR\"}";
                        var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");

                        request.Content = stringcontent;
                        request.Headers.Add("Authorization", AuthAux);
                        request.Headers.Add("client_id", client_id);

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
            else
            {
                using (var handler = new HttpClientHandler())
                {
                    // Certificado do cliente (substitua o caminho e a senha conforme necessário)
                    handler.ClientCertificates.Add(new X509Certificate2(Program.certificadoCaminho, Program.certificadoSenha));

                    using (var client = new HttpClient(handler))
                    {
                        try
                        {
                            HttpRequestMessage request;
                            HttpResponseMessage response;
                            string responsebody;
                            string URIaux = "";
                            string AuthAux = "";
                            string client_id = "";



                            URIaux = "https://api.sicoob.com.br/pix/api/v2/cob/" + txid;
                            AuthAux = "Bearer " + token;
                            client_id = Program.client_id_Prod;


                            request = new HttpRequestMessage(HttpMethod.Patch, URIaux);
                            var stringdata = "{\"status\": \"REMOVIDA_PELO_USUARIO_RECEBEDOR\"}";
                            var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");

                            request.Content = stringcontent;
                            request.Headers.Add("Authorization", AuthAux);
                            request.Headers.Add("client_id", client_id);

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
            }
        }

        public static async Task<Token> GerarTokenSicoob()
        {
                string responsebody;
                string url = "https://auth.sicoob.com.br/auth/realms/cooperado/protocol/openid-connect/token";
                string clientID = Program.client_id_Prod;
            //string certificadoCaminho = @"C:\Users\Jean\Desktop\cert\bin\cert\nomeCertificado.p12";
            //string certificadoSenha = "159075";

            // Criar instância do HttpClient
            using (HttpClient client = new HttpClient())
                {
                try
                {
                    // Carregar certificado
                    X509Certificate2 certificado = new X509Certificate2(Program.certificadoCaminho, Program.certificadoSenha);

                    // Configurar o handler com o certificado
                    var handler = new HttpClientHandler();
                    handler.ClientCertificates.Add(certificado);
                    handler.UseProxy = false; // Dependendo da configuração, pode ser necessário desabilitar o uso de proxy

                    // Configurar o cliente HTTP com o handler personalizado
                    using (HttpClient certClient = new HttpClient(handler))
                    {
                        // Configurar os parâmetros da requisição
                        var parametros = new Dictionary<string, string>
                {
                    { "grant_type", "client_credentials" },
                    { "client_id", clientID },
                    { "scope", "cob.read cob.write cobv.write cobv.read lotecobv.write lotecobv.read pix.write pix.read webhook.read webhook.write payloadlocation.write payloadlocation.read" }
                };

                        // Converter os parâmetros para o formato x-www-form-urlencoded
                        var conteudo = new FormUrlEncodedContent(parametros);

                        // Enviar a requisição POST
                        var response = await certClient.PostAsync(url, conteudo);

                        // Processar a resposta
                        if (response.IsSuccessStatusCode)
                        {
                            responsebody = await response.Content.ReadAsStringAsync();

                            Token token = new Token();
                            token = JsonConvert.DeserializeObject<Token>(responsebody);
                            return token;
                        }
                        else
                        {
                            MessageBox.Show("erro ao gerar token Código: " +response.StatusCode.ToString());
                            return null;
                        }
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show("erro ao gerar token Erro:"+ex.Message);
                    return null;
                }
               }          
        }

        public static async Task<DadosPixConsulta> ConsultarPixSicoob(string txid, string token)
        {
            if (Program.modelo == "Homologação")
            {
                using (var client = new HttpClient())
                {
                    try
                    {
                        HttpRequestMessage request;
                        HttpResponseMessage response;
                        string responsebody;
                        string URIaux = "";
                        string AuthAux = "";
                        string client_id = "";

                        URIaux = "https://sandbox.sicoob.com.br/sicoob/sandbox/pix/api/v2/cob/" + txid;
                        AuthAux = Program.token_sicoob;
                        client_id = Program.client_id;

                        


                        request = new HttpRequestMessage(HttpMethod.Get, URIaux);

                        request.Headers.Add("Authorization", AuthAux);
                        request.Headers.Add("client_id", client_id);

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
            else
            {
                using (var handler = new HttpClientHandler())
                {
                    // Certificado do cliente (substitua o caminho e a senha conforme necessário)
                    handler.ClientCertificates.Add(new X509Certificate2(Program.certificadoCaminho, Program.certificadoSenha));

                    using (var client = new HttpClient(handler))
                    {
                        try
                        {
                            HttpRequestMessage request;
                            HttpResponseMessage response;
                            string responsebody;
                            string URIaux = "";
                            string AuthAux = "";
                            string client_id = "";



                            URIaux = "https://api.sicoob.com.br/pix/api/v2/cob/" + txid;
                            AuthAux = "Bearer " + token;
                            client_id = Program.client_id_Prod;


                            request = new HttpRequestMessage(HttpMethod.Get, URIaux);

                            request.Headers.Add("Authorization", AuthAux);
                            request.Headers.Add("client_id", client_id);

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
            }
            
        }


        public static async Task<DadosDevolucao> PedidoDevolucaoSicoob(DadosPixConsulta dt,string token, string id)
        {
            if (Program.modelo == "Homologação")
            {
                using (var client = new HttpClient())
                {
                    try
                    {
                        HttpRequestMessage request;
                        HttpResponseMessage response;
                        string responsebody;

                        string URIaux = "";
                        string AuthAux = "";
                        string client_id = "";
                        
                            URIaux = "https://sandbox.sicoob.com.br/sicoob/sandbox/pix/api/v2/pix/" + dt.pix[0].endToEndId + "/devolucao/" + id;
                            AuthAux = Program.token_sicoob;
                            client_id = Program.client_id;
                        


                        request = new HttpRequestMessage(HttpMethod.Put, URIaux);
                        var requestData = new { valor = dt.pix[0].valor };
                        var stringdata = JsonConvert.SerializeObject(requestData);
                        var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");
                        request.Content = stringcontent;

                        request.Headers.Add("Authorization", AuthAux);

                        request.Headers.Add("client_id", client_id);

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
            else {
                using (var handler = new HttpClientHandler())
                {
                    // Certificado do cliente (substitua o caminho e a senha conforme necessário)
                    handler.ClientCertificates.Add(new X509Certificate2(Program.certificadoCaminho, Program.certificadoSenha));

                    using (var client = new HttpClient(handler))
                    {
                        try
                        {
                            HttpRequestMessage request;
                            HttpResponseMessage response;
                            string responsebody;

                            string URIaux = "";
                            string AuthAux = "";
                            string client_id = "";

                            URIaux = "https://api.sicoob.com.br/pix/api/v2/pix/" + dt.pix[0].endToEndId + "/devolucao/" + id;
                            AuthAux = "Bearer " + token;
                            client_id = Program.client_id_Prod;



                            request = new HttpRequestMessage(HttpMethod.Put, URIaux);
                            var requestData = new { valor = dt.pix[0].valor };
                            var stringdata = JsonConvert.SerializeObject(requestData);
                            var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");
                            request.Content = stringcontent;

                            request.Headers.Add("Authorization", AuthAux);

                            request.Headers.Add("client_id", client_id);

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
        public static async Task<DadosDevolucao> ConsultarDevolucaoSicoob(DadosPixConsulta dt,string token, string id)
        {
            if (Program.modelo == "Homologação")
            {
                using (var client = new HttpClient())
                {
                    try
                    {
                        HttpRequestMessage request;
                        HttpResponseMessage response;
                        string responsebody;

                        string URIaux = "";
                        string AuthAux = "";
                        string client_id = "";
                        
                            URIaux = "https://sandbox.sicoob.com.br/sicoob/sandbox/pix/api/v2/pix/" + dt.pix[0].endToEndId + "/devolucao/" + id;
                            AuthAux = Program.token_sicoob;
                            client_id = Program.client_id;
                        


                        request = new HttpRequestMessage(HttpMethod.Get, URIaux);
                        //var stringdata = JsonConvert.SerializeObject(valor);
                        //var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");
                        //request.Content = stringcontent;

                        request.Headers.Add("Authorization", AuthAux);

                        request.Headers.Add("client_id", client_id);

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
            else {
                using (var handler = new HttpClientHandler())
                {
                    // Certificado do cliente (substitua o caminho e a senha conforme necessário)
                    handler.ClientCertificates.Add(new X509Certificate2(Program.certificadoCaminho, Program.certificadoSenha));

                    using (var client = new HttpClient(handler))
                    {
                        try
                        {
                            HttpRequestMessage request;
                            HttpResponseMessage response;
                            string responsebody;

                            string URIaux = "";
                            string AuthAux = "";
                            string client_id = "";

                            URIaux = "https://api.sicoob.com.br/pix/api/v2/pix/" + dt.pix[0].endToEndId + "/devolucao/" + id;
                            AuthAux = "Bearer " + token;
                            client_id = Program.client_id_Prod;



                            request = new HttpRequestMessage(HttpMethod.Get, URIaux);
                            //var stringdata = JsonConvert.SerializeObject(valor);
                            //var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");
                            //request.Content = stringcontent;

                            request.Headers.Add("Authorization", AuthAux);

                            request.Headers.Add("client_id", client_id);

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
    }
}
