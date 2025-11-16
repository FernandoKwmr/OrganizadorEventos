using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrganizadorEventos.Models
{
    public class Evento
    {
        public string NomeEvento { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }
        public int QntParticipantes { get; set; }
        public string LocalEvento { get; set; }
        public double CustoParticipante { get; set; }

        public int Duracao
        {
            get => DataTermino.Subtract(DataInicio).Days;
        }
        public double ValorTotal
        {
            get
            {
                double total = QntParticipantes * CustoParticipante * Duracao;

                return total;
            }
        }
    }
}