using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwPix.Models
{
    public class DadosDevolucao
    {
        public Horario horario { get; set; }
        public string id { get; set; }
        public string motivo { get; set; }
        public string rtrId { get; set; }
        public string status { get; set; }
        public string valor { get; set; }
    }
}

public class Horario
{
    public DateTime liquidacao { get; set; }
    public DateTime solicitacao { get; set; }
}

