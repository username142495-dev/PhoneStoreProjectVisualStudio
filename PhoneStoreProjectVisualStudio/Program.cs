using PhoneStoreProjectVisualStudio;
using PhoneStoreProjectVisualStudio.Models;

Console.WriteLine("Hello, World!");

StoreService storeService = new StoreService();
var phone = new Phone { Id = 1, Description = "Samsung Galaxy S24" };
await storeService.create(phone);

var results = storeService.Read(new Phone { Description = "Samsung Galaxy S24" });
foreach (var p in results)
{
    Console.WriteLine($"Found phone: {p.Description}");
}

var customer = new Customer { Id = 1, Name = "Alice" };
await storeService.update(1, customer);
storeService.delete(1);

Console.WriteLine("All operations completed!");
