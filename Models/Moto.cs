using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OficinaMotos.Models
{
    public  class Moto
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }

        public string Placa { get; set; }

        public int Ano { get; set; }

        public string Cor { get; set; }

        public string Modelo { get; set; }
        
    }
}
