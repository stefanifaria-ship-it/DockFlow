using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace Dock.Models
{
    public class NovoProcesso
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
    }
}
