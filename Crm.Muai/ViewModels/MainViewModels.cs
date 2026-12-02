using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Crm.Muai.Models;
using Crm.Muai.Persistence;
using Crm.Muai.Views;
using System.Collections.ObjectModel;

namespace Crm.Muai.ViewModels
{
    public partial class MainViewModels : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Customer> _customers;

        [ObservableProperty]
        private bool _refreshing;

        [RelayCommand]
        private async Task LoadCustomersAsync()
        {
            await Task.Run(
                () =>
                {
                    using CrmDbContext dbContext = new CrmDbContext();

                    this.Customers = new ObservableCollection<Customer>
                    (dbContext.Customers);

                    Refreshing = false;
                });
        }

        [RelayCommand]
        private void Showing()
        {
            Refreshing = true;
        }
        [RelayCommand]
        private async Task ShowNewCustomerForAsync()
        {
            await Shell.Current.GoToAsync(
                nameof(CustomerEditPage),
                parameters: new Dictionary<string, object>
            {
                   {"ParentRefreshAction", (Func<Customer,Task>)RefreshAddedAsync},
                   {"Item", new Customer() },
                   {"IsNewItem", true }
            });


        }
        private Task RefreshAddedAsync(Customer AddedCustomer)
        {
            Customers.Add(AddedCustomer);
            return Task.CompletedTask;
        }
        [RelayCommand]
        public void DeleteCustomer(Customer customer)
        {
            using var dbContext = new CrmDbContext();
            dbContext.Customers.Remove(customer);
            dbContext.SaveChanges();

            Customers.Remove(customer);
        }
        [RelayCommand]
        public async Task ShowDetailFormAsync(Customer customer)
        {
            await Shell.Current.GoToAsync(
               nameof(CustomerDetailPage),
               parameters: new Dictionary<string, object>
               {
                   {"ParentRefreshAction", (Func<Customer,Task>)RefreshEditedAsync},
                   {"Item", customer},
                   {"IsNewItem", false }
               });
        }
        public async Task RefreshEditedAsync(Customer updatedCustomer)
        {
            {
                int editedItemIndex = -1;
                await Task.Run(() =>
                {
                    /*editedItemIndex = Customers
                    .Select ((customer, index) => new { customer, index }
                    .First(item => item.customer.Id == updatedCustomer.Id.index));*/
                    editedItemIndex = Customers
                    .Select((customer, index) => new { customer, index })
                    .First(item => item.customer.Id == updatedCustomer.Id)
                    .index;
                });

                if (editedItemIndex == -1)
                {
                    return;
                }
                Customers[editedItemIndex] = updatedCustomer;

            }
        }
    } 
}

