using System;
using System.Collections.Generic;

List<Contact> contacts = new List<Contact>();
ContactManager manager = new ContactManager(contacts);
bool running = true;
do
{
    Console.WriteLine("Choose 1-6: ");
    Console.WriteLine("\n1. Add contact");
    Console.WriteLine("2. Print contacts");
    Console.WriteLine("3. Remove contact");
    Console.WriteLine("4. Find contact");
    Console.WriteLine("5. Edit contact");
    Console.WriteLine("6. Exit");
    if (int.TryParse(Console.ReadLine().Trim(), out int choice))
    {
        if (choice > 0 && choice <= 6)
        {
            switch (choice)
            {
                case 1:
                    manager.AddContact(contacts);
                    break;
                case 2:
                    manager.PrintContacts(contacts);
                    break;
                case 3:
                    manager.RemoveContact(contacts);
                    break;
                case 4:
                    manager.FindContact(contacts);
                    break;
                case 5:
                    manager.EditContact(contacts);
                    break;
                case 6:
                    Exit();
                    break;
            }
        }
        else
        {
            Console.WriteLine("Invalid Input!");
        }
    }
    else
    {
        Console.WriteLine("Invalid Input!");
    }
} while (running == true);

void Exit()
{
    running = false;
}