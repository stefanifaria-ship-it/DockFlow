using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace Dock
{
    [Table("dados")]
    public class Dados
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        [NotNull, MaxLength(100)]
        public string Nome { get; set; }
        [MaxLength(200), NotNull]
        public string Email { get; set; }

    }
}
