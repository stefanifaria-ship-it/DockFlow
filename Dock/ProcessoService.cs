using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using SQLite;

namespace Dock
{
    public static class ProcessoService
    {
        static SQLiteAsyncConnection? _database;

        public static Processo? SelectedProcesso { get; set; }

        static async Task Init()
        {
            if (_database != null)
                return;

            var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var dbPath = Path.Combine(documentsPath, "processos.db3");

            _database = new SQLiteAsyncConnection(dbPath);
            await _database.CreateTableAsync<Processo>();
        }

        public static async Task<List<Processo>> GetProcessosAsync(string? status = null)
        {
            await Init();

            if (string.IsNullOrEmpty(status))
                return await _database!.Table<Processo>().ToListAsync();

            return await _database!.Table<Processo>().Where(p => p.Status == status).ToListAsync();
        }

        public static async Task<Processo> GetByIdAsync(int id)
        {
            await Init();
            return await _database!.Table<Processo>().Where(p => p.Id == id).FirstOrDefaultAsync();
        }

        public static async Task<int> SaveProcessoAsync(Processo processo)
        {
            await Init();

            if (processo.Id != 0)
            {
                return await _database!.UpdateAsync(processo);
            }
            else
            {
                return await _database!.InsertAsync(processo);
            }
        }

        public static async Task<int> DeleteProcessoAsync(Processo processo)
        {
            await Init();
            return await _database!.DeleteAsync(processo);
        }
    }
}
