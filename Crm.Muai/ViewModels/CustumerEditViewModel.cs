using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Crm.Muai.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Crm.Muai.ViewModels
{
    public partial class CustumerEditViewModel : CustomerDetailViewModel
    {
        [ObservableProperty]
        private bool _isNewItem;

        [ObservableProperty]
        private string _customerEditTitle;
        /*[ObservableProperty]
        private Customer _cust;
        protected Func<Customer, Task> ParentRefreshAction { get; set; }*/

        public override void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query != null)
            {
                /*if (query.TryGetValue("Item",out var currentCustomer))
                {
                    Cust = (Customer) currentCustomer;
                }
                if (query.TryGetValue("ParameterRefreshAction", out object? parentRefreshAction))
                {
                    ParentRefreshAction=(Func<Customer, Task>) parentRefreshAction;
                }*/
                if (query.TryGetValue(
                    "IsNewItem",out object? isNew))
                {
                    IsNewItem = (bool)isNew;
                    CustomerEditTitle = IsNewItem ? "Nuevo contacto" : "Editar contacto";
                }
                base.ApplyQueryAttributes(query);
                query.Clear();

            }
        }

         [RelayCommand]
         public async Task SaveAsync()
         {
             //Guardamos en la base de datos
             using CrmDbContext dbContext = new CrmDbContext();
             if (IsNewItem) 
             {
                 await dbContext.Customers.AddAsync(Customer);
             }
             else
             {
                 dbContext.Customers.Attach(Customer);
                 dbContext.Entry(Customer).State = EntityState.Modified;
             }
             //await dbContext.Customers.AddAsync(Customer);
             await dbContext.SaveChangesAsync();
             //Agregamos/actualizamos el cliente a la coleccion Customer de la pantalla
             //padre invocando a ParentRefrestAction
             await ParentRefreshAction(Customer);
             //Return a la pantalla father
             await Shell.Current.GoToAsync("..");
         }
    }
}
