using Newtonsoft.Json;
using SwPix.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Windows.Media.Protection.PlayReady;
using Windows.Security.Cryptography.Certificates;
using System.Net.Http;
using System.Net;
namespace SwPix.API
{
    internal class PixAPI_Inter
    {
        
        
        public static string permissoes = "cob.write cob.read pix.write pix.read";
        public static X509Certificate2 certificate;
        public static async Task<DadosPix> GerarPixInter(ReqPix reqpix, string token, string txid)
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

                        URIaux = "https://cdpj-sandbox.partners.uatinter.co/pix/v2/cob/" + txid;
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
            else
            {
                using (var handler = new HttpClientHandler())
                {
                    // Certificado do cliente (substitua o caminho e a senha conforme necessário)
                    handler.ClientCertificates.Add(certificate);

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




                            URIaux = "https://cdpj.partners.bancointer.com.br/pix/v2/cob/" + txid;
                            AuthAux = "Bearer " + token;
                            //client_id = Program.client_id_Prod;



                            request = new HttpRequestMessage(HttpMethod.Put, URIaux);
                            var stringdata = JsonConvert.SerializeObject(reqpix);
                            var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");
                            request.Content = stringcontent;

                            request.Headers.Add("Authorization", AuthAux);

                            //request.Headers.Add("client_id", client_id);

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
                                MessageBox.Show("erro ao gerar Pix Código: " + response.StatusCode.ToString());

                                return null;
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("erro ao gerar Pix Erro: " + ex.Message);

                            return null;
                        }

                    }
                }
            }
        }

        public static async Task<DadosPix> RemoverPixInter(string token, string txid)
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
                    handler.ClientCertificates.Add(certificate);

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



                            URIaux = "https://cdpj.partners.bancointer.com.br/pix/v2/cob/" + txid;
                            AuthAux = "Bearer " + token;
                            //client_id = Program.client_id_Prod;


                            request = new HttpRequestMessage(HttpMethod.Patch, URIaux);
                            var stringdata = "{\"status\": \"REMOVIDA_PELO_USUARIO_RECEBEDOR\"}";
                            var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");

                            request.Content = stringcontent;
                            request.Headers.Add("Authorization", AuthAux);
                            //request.Headers.Add("client_id", client_id);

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



        public static async Task<Token> GerarTokenInter()
        {
            string responsebody;
            if (Program.modelo == "Homologação")
            {
                using (HttpClient client = new HttpClient())
                {
                    try
                    {



                        String url = "https://cdpj-sandbox.partners.uatinter.co/oauth/v2/token";
                        var handler = new HttpClientHandler();
                        //handler.ClientCertificateOptions = ClientCertificateOption.Manual;                    
                        String certPem = File.ReadAllText(Program.certificadoCaminho);
                        String keyPem = File.ReadAllText(Program.certificadoSenha);
                        byte[] pfxBytes;
                        X509Certificate2 cert = X509Certificate2.CreateFromPem(certPem, keyPem);
                        pfxBytes = cert.Export(X509ContentType.Pkcs12);
                        certificate = new X509Certificate2(pfxBytes);
                        handler.ClientCertificates.Add(certificate);
                        handler.UseProxy = false;
                        handler.SslProtocols = SslProtocols.Tls12;
                        // Configurar o cliente HTTP com o handler personalizado
                        using (HttpClient certClient = new HttpClient(handler))
                        {
                            var parametros = new[]
                                {
                                new KeyValuePair<string, string>("client_id", Program.client_id_Prod),
                                new KeyValuePair<string, string>("client_secret", Program.client_secret_Prod),
                                new KeyValuePair<string, string>("scope", permissoes),
                                new KeyValuePair<string, string>("grant_type", "client_credentials")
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
                                MessageBox.Show("erro ao gerar token Código: " + response.StatusCode.ToString());
                                return null;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("erro ao gerar token Erro:" + ex.Message);
                        return null;
                    }
                }
            }
            else
            {
                using (HttpClient client = new HttpClient())
                {
                    try
                    {



                        String url = "https://cdpj.partners.bancointer.com.br/oauth/v2/token";
                        var handler = new HttpClientHandler();
                        //handler.ClientCertificateOptions = ClientCertificateOption.Manual;                    
                        String certPem = File.ReadAllText(Program.certificadoCaminho);
                        String keyPem = File.ReadAllText(Program.certificadoSenha);
                        byte[] pfxBytes;
                        X509Certificate2 cert = X509Certificate2.CreateFromPem(certPem, keyPem);
                        pfxBytes = cert.Export(X509ContentType.Pkcs12);
                        certificate = new X509Certificate2(pfxBytes);
                        handler.ClientCertificates.Add(certificate);
                        handler.UseProxy = false;
                        handler.SslProtocols = SslProtocols.Tls12;
                        // Configurar o cliente HTTP com o handler personalizado
                        using (HttpClient certClient = new HttpClient(handler))
                        {
                            var parametros = new[]
                                {
                                new KeyValuePair<string, string>("client_id", Program.client_id_Prod),
                                new KeyValuePair<string, string>("client_secret", Program.client_secret_Prod),
                                new KeyValuePair<string, string>("scope", permissoes),
                                new KeyValuePair<string, string>("grant_type", "client_credentials")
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
                                MessageBox.Show("erro ao gerar token Código: " + response.StatusCode.ToString());
                                return null;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("erro ao gerar token Erro:" + ex.Message);
                        return null;
                    }
                }
            }

        }

        public static async Task<DadosPixConsulta> ConsultarPixInter(string txid, string token)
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
                    handler.ClientCertificates.Add(certificate);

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



                            URIaux = "https://cdpj.partners.bancointer.com.br/pix/v2/cob/" + txid;
                            AuthAux = "Bearer " + token;
                            //client_id = Program.client_id_Prod;


                            request = new HttpRequestMessage(HttpMethod.Get, URIaux);

                            request.Headers.Add("Authorization", AuthAux);
                            //request.Headers.Add("client_id", client_id);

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


        public static async Task<DadosDevolucao> PedidoDevolucaoInter(DadosPixConsulta dt, string token, string id)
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
            else
            {
                using (var handler = new HttpClientHandler())
                {
                    // Certificado do cliente (substitua o caminho e a senha conforme necessário)
                    handler.ClientCertificates.Add(certificate);

                    using (var client = new HttpClient(handler))
                    {
                        try
                        {
                            HttpRequestMessage request;
                            HttpResponseMessage response;
                            string responsebody;

                            string URIaux = "";
                            string AuthAux = "";
                            //string client_id = "";

                            URIaux = "https://cdpj.partners.bancointer.com.br/pix/v2/pix/" + dt.pix[0].endToEndId + "/devolucao/" + id;
                            AuthAux = "Bearer " + token;
                            //client_id = Program.client_id_Prod;



                            request = new HttpRequestMessage(HttpMethod.Put, URIaux);
                            var requestData = new { valor = dt.pix[0].valor };
                            var stringdata = JsonConvert.SerializeObject(requestData);
                            var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");
                            request.Content = stringcontent;

                            request.Headers.Add("Authorization", AuthAux);

                           // request.Headers.Add("client_id", client_id);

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
        public static async Task<DadosDevolucao> ConsultarDevolucaoInter(DadosPixConsulta dt, string token, string id)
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
            else
            {
                using (var handler = new HttpClientHandler())
                {
                    // Certificado do cliente (substitua o caminho e a senha conforme necessário)
                    handler.ClientCertificates.Add(certificate);

                    using (var client = new HttpClient(handler))
                    {
                        try
                        {
                            HttpRequestMessage request;
                            HttpResponseMessage response;
                            string responsebody;

                            string URIaux = "";
                            string AuthAux = "";
                            //string client_id = "";

                            URIaux = "https://cdpj.partners.bancointer.com.br/pix/v2/pix/" + dt.pix[0].endToEndId + "/devolucao/" + id;
                            AuthAux = "Bearer " + token;
                            //client_id = Program.client_id_Prod;



                            request = new HttpRequestMessage(HttpMethod.Get, URIaux);
                            //var stringdata = JsonConvert.SerializeObject(valor);
                            //var stringcontent = new StringContent(stringdata, Encoding.UTF8, "application/json");
                            //request.Content = stringcontent;

                            request.Headers.Add("Authorization", AuthAux);

                            //request.Headers.Add("client_id", client_id);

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
