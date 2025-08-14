namespace HealthcareSystem.Repository
{
    /// <summary>
    /// Generic repository class for entity storage and retrieval
    /// </summary>
    /// <typeparam name="T">The type of entity to manage</typeparam>
    public class Repository<T>
    {
        private readonly List<T> items;

        public Repository()
        {
            items = new List<T>();
        }

        /// <summary>
        /// Adds an item to the repository
        /// </summary>
        /// <param name="item">The item to add</param>
        public void Add(T item)
        {
            items.Add(item);
        }

        /// <summary>
        /// Gets all items from the repository
        /// </summary>
        /// <returns>List of all items</returns>
        public List<T> GetAll()
        {
            return new List<T>(items);
        }

        /// <summary>
        /// Gets the first item that matches the predicate condition
        /// </summary>
        /// <param name="predicate">The condition to match</param>
        /// <returns>First matching item or null if not found</returns>
        public T? GetById(Func<T, bool> predicate)
        {
            return items.FirstOrDefault(predicate);
        }

        /// <summary>
        /// Removes items that match the predicate condition
        /// </summary>
        /// <param name="predicate">The condition to match for removal</param>
        /// <returns>True if any items were removed, false otherwise</returns>
        public bool Remove(Func<T, bool> predicate)
        {
            var itemsToRemove = items.Where(predicate).ToList();
            if (itemsToRemove.Count > 0)
            {
                foreach (var item in itemsToRemove)
                {
                    items.Remove(item);
                }
                return true;
            }
            return false;
        }
    }
}