using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwPix.Models
{
    public class ReqPix
    {

        public Calendario calendario { get; set; }
        //public Devedor devedor { get; set; }
        public Valor valor { get; set; }
        public string chave { get; set; }
        public string solicitacaoPagador { get; set; }


        public class Calendario
        {
            public int expiracao { get; set; }
        }

        //public class Devedor
        //{
        //    public string cnpj { get; set; }
        //    public string nome { get; set; }
        //}

        public class Valor
        {
            public string original { get; set; }
            public int modalidadeAlteracao { get; set; }
        }

    }
}




