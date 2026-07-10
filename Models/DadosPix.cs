using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwPix.Models
{
    public class DadosPix
    {
        public string status { get; set; }
        public Calendario calendario { get; set; }
        public string location { get; set; }
        public string textoImagemQRcode { get; set; }
        public string txid { get; set; }
        public int revisao { get; set; }
        public Devedor devedor { get; set; }
        public Valor valor { get; set; }
        public string chave { get; set; }
        public string solicitacaoPagador { get; set; }
        public string brcode { get; set; }
        public string pixCopiaECola {  get; set; }
        //public Pix pix { get; set; }

        public class Calendario
        {
            public DateTime criacao { get; set; }
            public string expiracao { get; set; }
        }

        public class Devedor
        {
            public string cpf { get; set; }
            public string nome { get; set; }
        }

        public class Valor
        {
            public string original { get; set; }
        }
        //public class Pix
        //{
        //    public string endToEndId { get; set; }
        //    public string valor {  get; set; }
        //    public string horario { get; set; }
        //    public string txid { get; set; }
        //}


    }
}


    

