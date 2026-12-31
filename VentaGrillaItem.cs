using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryTesisVentas
{
    public class VentaGrillaItem
    {
        public int IdVenta { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal Total { get; set; }
        public int? IdCliente { get; set; }
        public bool TieneCuentaCorriente { get; set; }
        public decimal Saldo { get; set; }
        public string EstadoCuenta { get; set; }
        public string ClienteNombre { get; set; }
        public string Detalle { get; set; }
    }
}
