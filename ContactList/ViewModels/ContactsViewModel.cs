using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactList.Models;
using ContactList.Services;
using ContactList.Views;

namespace ContactList.ViewModels
{
    public partial class ContactsViewModel : ObservableObject
    {
        public ObservableCollection<ContactItem> Contacts => ContactRepository.Contacts;

        [ObservableProperty]
        private ContactItem? selectedContact;

        partial void OnSelectedContactChanged(ContactItem? value)
        {
            if (value != null)
            {
                OpenDetailsCommand.Execute(value);
            }
        }

        [RelayCommand]
        private async Task OpenDetails(ContactItem contact)
        {
            await Application.Current!.MainPage!.Navigation
                .PushAsync(new ContactDetailsPage(contact));

            SelectedContact = null;
        }

        [RelayCommand]
        private async Task GoToAddContact()
        {
            await Application.Current!.MainPage!.Navigation
                .PushAsync(new AddContactPage());
        }
    }
}