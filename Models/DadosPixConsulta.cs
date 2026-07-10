using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwPix.Models
{
    public class DadosPixConsulta
    {
        public string brcode { get; set; }
        public int revisao { get; set; }
        public string txid { get; set; }
        public Calendario calendario { get; set; }
        public string status { get; set; }
        public string chave { get; set; }
        public string solicitacaoPagador { get; set; }
        public Valor valor { get; set; }
        public bool permiteAlteracao { get; set; }
        public object[] infoAdicionais { get; set; }
        public string payloadURL { get; set; }
        public Pix[] pix { get; set; }
    }

    public class Calendario
    {
        public DateTime criacao { get; set; }
        public string expiracao { get; set; }
    }

    public class Valor
    {
        public string original { get; set; }
        public int modalidadeAlteracao { get; set; }
    }

    public class Pix
    {
        public string endToEndId { get; set; }
        public string txid { get; set; }
        public string valor { get; set; }
        public DateTime horario { get; set; }
        public string nomePagador { get; set; }
        public Pagador pagador { get; set; }
        public object[] devolucoes { get; set; }
    }

    public class Pagador
    {
        public string nome { get; set; }
        public string cpf { get; set; }
    }
}

