using CustomerApi.Models;

namespace CustomerApi.Service
{
    public interface ICustomer
    {
        Task AddCustomer(Customer customer);
    }
}
