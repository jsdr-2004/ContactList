using System.Collections.ObjectModel;
using ContactList.Models;

namespace ContactList.Services
{
    public static class ContactRepository
    {
        public static ObservableCollection<ContactItem> Contacts { get; }
            = new ObservableCollection<ContactItem>();
    }
}