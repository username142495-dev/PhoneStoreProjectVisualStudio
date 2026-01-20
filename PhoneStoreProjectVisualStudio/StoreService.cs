using PhoneStoreProjectVisualStudio.Data;
using PhoneStoreProjectVisualStudio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PhoneStoreProjectVisualStudio
{

    internal class StoreService : IStoreService
    {
        private readonly List<Phone> _phones = new List<Phone>();

        public async Task create(Phone phone)
        {
            await Task.Run(() => _phones.Add(phone));
        }

        public void delete(int id)
        {
            var phone = _phones.FirstOrDefault(p => p.Id == id);
            if (phone != null)
            {
                _phones.Remove(phone);
            }
        }

        public List<Phone> Read(Phone description)
        {
            return _phones.Where(p => p.Description == description.Description).ToList();
        }

        public async Task update(int id, Customer customer)
        {
            await Task.Run(() =>
            {
                var phone = _phones.FirstOrDefault(p => p.Id == id);
                if (phone != null)
                {
                    phone.Customer = customer;
                }
            });
        }
    }
}
