using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactList.Models;

namespace ContactList.ViewModels
{
    public partial class ContactDetailsViewModel : ObservableObject
    {
        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string phoneNumber = string.Empty;

        [ObservableProperty]
        private string description = string.Empty;

        public ContactDetailsViewModel(ContactItem contact)
        {
            Name = contact.Name;
            Email = contact.Email;
            PhoneNumber = contact.PhoneNumber;
            Description = contact.Description;
        }

        [RelayCommand]
        private async Task GoBack()
        {
            await Application.Current!.MainPage!.Navigation.PopAsync();
        }
    }
}