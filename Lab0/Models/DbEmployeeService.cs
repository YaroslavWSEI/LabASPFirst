namespace Lab0.Models;

public class DbEmployeeService(AddDbContext context) : IContactService
{
    public List<Contact> GetContacts()
    {
        return context.Contacts.ToList();
    }

    public Contact? GetContact(int id)
    {
        return context.Contacts.Find(id);
    }

    public void CreateContact(Contact contact)
    {
        context.Contacts.Add(contact);
        context.SaveChanges();
    }

    public bool UpdateContact(Contact contact)
    {
        if (!context.Contacts.Any(c => c.Id == contact.Id))
            return false;

        context.Contacts.Update(contact);
        context.SaveChanges();
        return true;
    }

    public bool DeleteContactById(int id)
    {
        var contact = context.Contacts.Find(id);
        if (contact == null)
            return false;

        context.Contacts.Remove(contact);
        context.SaveChanges();
        return true;
    }
}