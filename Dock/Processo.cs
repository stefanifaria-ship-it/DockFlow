using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace Dock
{
    [Table("Processos")]
    public class Processo
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Cliente { get; set; } = "";
        public string NomeProcesso { get; set; } = "";
        public string Status { get; set; } = "Andamento";
        public string CaminhoPDF { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telefone { get; set; } = "";
        public string MotivoReprovacao { get; set; } = "";
    }
}
