using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Crm.Muai.Models;
using Crm.Muai.Persistence;
using Crm.Muai.Views;
using Microsoft.EntityFrameworkCore;

namespace Crm.Muai.ViewModels
{
    public partial class CustomerDetailViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private Customer _customer;

        public Func<Customer, Task> ParentRefreshAction { get; set; }

        public virtual void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out object? curremtItem))
            {
                Customer = (Customer) curremtItem;
            }
            if(query.TryGetValue("ParentRefreshAction", out object? parentRefreshAction))
            {
                ParentRefreshAction = (Func<Customer, Task>)parentRefreshAction;
            }

            query.Clear();
        }
        [RelayCommand]
        public async Task ShowEditFormAsync()
        {
            CrmDbContext dbContext = new CrmDbContext();
            Customer? editedItem = await dbContext
                .Customers
                .FirstOrDefaultAsync<Customer>(c=>c.Id == Customer.Id);
            await Shell.Current.GoToAsync(nameof(CustomerEditPage),
                parameters: new Dictionary<string, object>
            {
                    {"Item", editedItem },
                    {"ParentRefreshAction", (Func<Customer,Task>)ItemEditdAnsync},
                    {"IsNewItem",false}
            });
        }

        public async Task ItemEditdAnsync(Customer customer)
        {
            Customer = customer;
            await ParentRefreshAction(customer);
        }
    }
}
