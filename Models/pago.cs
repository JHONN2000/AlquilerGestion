using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlquilerGestion.Models
{
    [Table("pago")]
    public class pago
    {
        [Key]
        [Column("id_pagos")]
        public int idPagos { get; set; }

        [Column("fecha_pago")]
        public DateTime fechaPago { get; set; }

        [Column("monto", TypeName = "decimal(10,2)")]
        public decimal monto { get; set; }

        [Column("qr")]
        public string? qr { get; set; }

        [Column("id_inquilino")]
        public int idInquilino { get; set; }
    }
}