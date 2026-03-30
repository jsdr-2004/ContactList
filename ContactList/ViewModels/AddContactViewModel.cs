using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactList.Models;
using ContactList.Services;
using ContactList.Views;

namespace ContactList.ViewModels
{
    public partial class AddContactViewModel : ObservableObject
    {
        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string phoneNumber = string.Empty;

        [ObservableProperty]
        private string description = string.Empty;

        [RelayCommand]
        private async Task SaveContact()
        {
            var contact = new ContactItem
            {
                Name = Name,
                Email = Email,
                PhoneNumber = PhoneNumber,
                Description = Description
            };

            ContactRepository.Contacts.Add(contact);

            Name = string.Empty;
            Email = string.Empty;
            PhoneNumber = string.Empty;
            Description = string.Empty;

            await Application.Current!.MainPage!.Navigation.PushAsync(new ContactsPage());
        }
    }
}