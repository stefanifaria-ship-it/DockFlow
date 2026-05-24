using SQLite;

namespace MeuProjeto.Models;

public class Usuario
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(100)]
    public string Nome { get; set; }

    [Unique]
    public int CPF { get; set; }

    public string Senha { get; set; }
}
CREATE TABLE Usuario(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome TEXT,
    Email TEXT UNIQUE,
    Senha TEXT
);