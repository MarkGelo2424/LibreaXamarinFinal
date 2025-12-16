using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SQLite;

namespace LibreaXamarinFinal.Data
{
    public class EntryDatabase
    {
        readonly SQLiteAsyncConnection _database;

        public EntryDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);

            _database.CreateTableAsync<LibreaXamarinFinal.Models.Entry>().Wait();
        }

        public Task<List<LibreaXamarinFinal.Models.Entry>> GetEntriesAsync()
        {
            return _database.Table<LibreaXamarinFinal.Models.Entry>().ToListAsync();
        }

        public Task<int> SaveEntryAsync(LibreaXamarinFinal.Models.Entry entry)
        {
            return _database.InsertAsync(entry);
        }

        public Task<int> DeleteEntryAsync(LibreaXamarinFinal.Models.Entry entry)
        {
            return _database.DeleteAsync(entry);
        }
    }
}
