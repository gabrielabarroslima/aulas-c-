using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinForms_ProjetoSesviços
{
    public class ItemServico
    {
        //declarar propriedades
        //atalho prop tab
        public string Descrição { get; set; }

        public DateTime Data { get; set; }

        public decimal Quantidade { get; set; }

        public decimal ValorUnitário { get; set; }

        public decimal SubTotal { get; set; }
    }
}
