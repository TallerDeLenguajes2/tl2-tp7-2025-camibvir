using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tienda.Models
{
    public class Presupuestos
    {
        public int idPresupuesto { get; set; }
        public string nombreDestinatario { get; set; }
        public string fechaCreacion { get; set; }
        List<PresupuestosDetalle> Detalles { get; set; }

        public Presupuestos(int idPresupuesto, string nombreDestinatario, string fechaCreacion)
        {
            this.idPresupuesto = idPresupuesto;
            this.nombreDestinatario = nombreDestinatario;
            this.fechaCreacion = fechaCreacion;
            this.Detalles = new List<PresupuestosDetalle>();
        }

    }
}         