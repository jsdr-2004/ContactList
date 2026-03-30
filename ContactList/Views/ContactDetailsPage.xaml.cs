using ContactList.Models;
using ContactList.ViewModels;

namespace ContactList.Views;

public partial class ContactDetailsPage : ContentPage
{
    public ContactDetailsPage(ContactItem contact)
    {
        InitializeComponent();
        BindingContext = new ContactDetailsViewModel(contact);
    }
}