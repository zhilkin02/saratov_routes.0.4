using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SQLite;
using SaratovRoutes.Models;

namespace SaratovRoutes.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        public DatabaseService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
        }

        // Инициализация таблиц
        public void InitializeTables()
        {
            try
            {
                _database.CreateTableAsync<Story>().Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка создания таблицы: {ex.Message}");
            }
        }

        // Метод для сохранения истории
        public async Task<int> SaveStoryAsync(Story story)
        {
            try
            {
                if (story == null)
                    throw new ArgumentNullException(nameof(story));

                if (story.Id != 0)
                {
                    return await _database.UpdateAsync(story);
                }
                else
                {
                    return await _database.InsertAsync(story);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения истории: {ex.Message}");
                return 0;
            }
        }

        // Метод для получения всех историй
        public async Task<List<Story>> GetStoriesAsync()
        {
            try
            {
                return await _database.Table<Story>()
                    .OrderByDescending(s => s.CreatedDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения историй: {ex.Message}");
                return new List<Story>();
            }
        }

        // Метод для удаления истории
        public async Task<int> DeleteStoryAsync(Story story)
        {
            try
            {
                if (story == null)
                    throw new ArgumentNullException(nameof(story));

                return await _database.DeleteAsync(story);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка удаления истории: {ex.Message}");
                return 0;
            }
        }

        // Метод для получения истории по ID
        public async Task<Story> GetStoryAsync(int id)
        {
            try
            {
                return await _database.Table<Story>()
                    .Where(s => s.Id == id)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения истории: {ex.Message}");
                return null;
            }
        }
    }
}