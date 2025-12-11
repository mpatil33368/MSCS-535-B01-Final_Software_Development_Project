using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;
using LocationHeatmapApp.Models;
using System;

namespace LocationHeatmapApp
{
    public class AppDatabase
    {
        readonly SQLiteAsyncConnection _db;

        public AppDatabase(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<LocationEntry>().Wait();
        }

        public Task<int> SaveLocationAsync(LocationEntry loc) => _db.InsertAsync(loc);

        public Task<List<LocationEntry>> GetAllLocationsAsync() => _db.Table<LocationEntry>().OrderBy(x => x.Timestamp).ToListAsync();
    }
}
