using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwPix.Models
{
    // MLUCIO 04 11 2023
    public class T_VENDA_PIX
    {
        public string TV_COD { get; set; }
        public string VA_COD { get; set; }
        public string VP_SEQ { get; set; }
        public Double? VP_VLR { get; set; }
        public string? PX_CHAVE { get; set; }
        public string? VP_TXID { get; set; }
        public string? VP_STATUS { get; set; }
        public DateTime? VP_DAT_HORA { get; set; }

        public string GerarTXID()
        {
            return Guid.NewGuid().ToString().Replace("-","");
        }
    }
}
