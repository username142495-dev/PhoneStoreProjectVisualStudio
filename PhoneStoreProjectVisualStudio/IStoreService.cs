using PhoneStoreProjectVisualStudio.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PhoneStoreProjectVisualStudio
{
    internal interface IStoreService
    {
        /// <summary>
        /// Creates
        /// </summary>
        /// <param name="phone">phone</param>
        Task create(Phone phone);
        /// <summary>
        /// Reads information
        /// </summary>
        /// <param name="Description">Description</param>
        /// <returns>Description</returns>
        List<Phone> Read(Phone Description);
        /// <summary>
        /// Updates Phone
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="customer_id">customer_id</param>
        /// <returns>returns updated phone</returns>
        Task update(int id, Customer customer_id);
        /// <summary>
        /// deletes
        /// </summary>
        /// <param name="id">id</param>
        void delete(int id);
    }
}
