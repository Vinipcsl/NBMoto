using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OficinaMotos.Models
{
    public class OrdemServico
    {
        public int Numero { get; set; }
        public DateTime DataEntrada { get; set; }
        public DateTime? DataSaida { get; set; }
        public string Defeito { get; set; }
        public string ServicosRealizados { get; set; }

        public string ClienteNome { get; set; }
        public string ClienteTelefone { get; set; }
        public string ClienteEndereco { get; set; }

        public string MotoPlaca { get; set; }
        public int MotoAno { get; set; }
        public string MotoCor { get; set; }
        public string MotoModelo { get; set; }

    }
}
