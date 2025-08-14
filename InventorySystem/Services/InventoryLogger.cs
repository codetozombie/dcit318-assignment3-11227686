using System.Text.Json;
using InventorySystem.Interfaces;

namespace InventorySystem.Services
{
    /// <summary>
    /// Generic logger for managing inventory items with file persistence
    /// </summary>
    /// <typeparam name="T">Type that implements IInventoryEntity</typeparam>
    public class InventoryLogger<T> where T : IInventoryEntity
    {
        private readonly List<T> _log;
        private readonly string _filePath;

        /// <summary>
        /// Initializes a new instance of the InventoryLogger class
        /// </summary>
        /// <param name="filePath">Path to the file for data persistence</param>
        public InventoryLogger(string filePath)
        {
            _log = new List<T>();
            _filePath = filePath;
        }

        /// <summary>
        /// Adds an item to the inventory log
        /// </summary>
        /// <param name="item">The item to add</param>
        public void Add(T item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item), "Item cannot be null");
            }

            // Check for duplicate IDs
            if (_log.Any(existingItem => existingItem.Id == item.Id))
            {
                throw new InvalidOperationException($"Item with ID {item.Id} already exists in the log");
            }

            _log.Add(item);
            Console.WriteLine($"Added item with ID {item.Id} to inventory log.");
        }

        /// <summary>
        /// Returns all items in the inventory log
        /// </summary>
        /// <returns>A copy of all items in the log</returns>
        public List<T> GetAll()
        {
            return new List<T>(_log);
        }

        /// <summary>
        /// Gets an item by its ID
        /// </summary>
        /// <param name="id">The ID to search for</param>
        /// <returns>The item with the specified ID, or default(T) if not found</returns>
        public T? GetById(int id)
        {
            return _log.FirstOrDefault(item => item.Id == id);
        }

        /// <summary>
        /// Removes an item from the log by ID
        /// </summary>
        /// <param name="id">The ID of the item to remove</param>
        /// <returns>True if item was removed, false if not found</returns>
        public bool Remove(int id)
        {
            var item = _log.FirstOrDefault(item => item.Id == id);
            if (item != null)
            {
                _log.Remove(item);
                Console.WriteLine($"Removed item with ID {id} from inventory log.");
                return true;
            }
            return false;
        }

        /// <summary>
        /// Serializes all items to a JSON file
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when file operations fail</exception>
        public void SaveToFile()
        {
            try
            {
                using (var fileStream = new FileStream(_filePath, FileMode.Create, FileAccess.Write))
                using (var writer = new StreamWriter(fileStream))
                {
                    var options = new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    };

                    var jsonData = JsonSerializer.Serialize(_log, options);
                    writer.Write(jsonData);
                }

                Console.WriteLine($"Successfully saved {_log.Count} items to {_filePath}");
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new InvalidOperationException($"Access denied when saving to file: {ex.Message}", ex);
            }
            catch (DirectoryNotFoundException ex)
            {
                throw new InvalidOperationException($"Directory not found when saving to file: {ex.Message}", ex);
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException($"IO error when saving to file: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Unexpected error when saving to file: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Deserializes items from a JSON file into the log collection
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when file operations fail</exception>
        public void LoadFromFile()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    Console.WriteLine($"File {_filePath} does not exist. Starting with empty inventory.");
                    return;
                }

                using (var fileStream = new FileStream(_filePath, FileMode.Open, FileAccess.Read))
                using (var reader = new StreamReader(fileStream))
                {
                    var jsonData = reader.ReadToEnd();
                    
                    if (string.IsNullOrWhiteSpace(jsonData))
                    {
                        Console.WriteLine("File is empty. Starting with empty inventory.");
                        return;
                    }

                    var options = new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    };

                    var loadedItems = JsonSerializer.Deserialize<List<T>>(jsonData, options);
                    
                    if (loadedItems != null)
                    {
                        _log.Clear();
                        _log.AddRange(loadedItems);
                        Console.WriteLine($"Successfully loaded {_log.Count} items from {_filePath}");
                    }
                    else
                    {
                        Console.WriteLine("No items found in file.");
                    }
                }
            }
            catch (FileNotFoundException ex)
            {
                throw new InvalidOperationException($"File not found when loading: {ex.Message}", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new InvalidOperationException($"Access denied when loading file: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Invalid JSON format in file: {ex.Message}", ex);
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException($"IO error when loading file: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Unexpected error when loading file: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Clears all items from the inventory log (useful for testing)
        /// </summary>
        public void Clear()
        {
            _log.Clear();
            Console.WriteLine("Inventory log cleared.");
        }

        /// <summary>
        /// Gets the count of items in the inventory log
        /// </summary>
        public int Count => _log.Count;
    }
}