namespace Lab0.Models;

public interface IContactService
{
    List<Contact> GetContacts();
    Contact? GetContact(int id);
    void CreateContact(Contact contact);
    bool UpdateContact(Contact contact);
    bool DeleteContactById(int id);

}