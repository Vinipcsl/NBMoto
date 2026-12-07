using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OficinaMotos.Models
{
    public class Atendimento
    {
        public int Id { get; set; }
        public int MotoId { get; set; }
        public string Defeito { get; set; }
        public DateTime DataEntrada { get; set; }
        public DateTime? DataSaida { get; set; }
        public string ServicosRealizados { get; set; }

    }
}
