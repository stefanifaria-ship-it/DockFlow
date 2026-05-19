using System;
using System.Collections.Generic;
using System.Text;

namespace Dock
{
    public class Processo
    {
        public string Cliente { get; set; } = "";
        public string NomeProcesso { get; set; } = "";
        public string Status { get; set; } = "Andamento";
        public string CaminhoPDF { get; set; } = "";
        
    }
}
