using System;
using System.Collections.Generic;

class ContactManager
{
    private List<Contact> _contacts;

    public ContactManager(List<Contact> contacts)
    {
        _contacts = contacts;
    }

    public void AddContact(List<Contact> contacts)
    {
        bool x = true;
        do
        {
            Console.Write("Enter name: ");
            string name = Console.ReadLine().Trim();

            string phone;

            bool z = true;
            do
            {
                Console.Write("Enter phone: ");
                string phoneInput = Console.ReadLine().Trim();
                phone = phoneInput.Replace(" ", "");

                if (phone.Length < 9 || phone.Length > 9)
                {
                    Console.WriteLine("Phone number must be 9 digits.");
                    continue;
                }
                else { z =  false; }

            } while (z == true);

            contacts.Add(new Contact(name, phone));

            bool y = true;
            do
            {
                Console.Write("Would you like to add another contact? (y/n): ");
                string choice = Console.ReadLine().Trim().ToLower();
                if (choice == "y")
                {
                    y = false;
                }
                else if (choice == "n")
                {
                    x = false;
                    y = false;
                }
                else
                {
                    Console.WriteLine("Invalid input!");
                }
            } while (y == true);
        } while (x == true);
    }

    public void RemoveContact(List<Contact> list)
    {
        if (list.Count == 0)
        {
            Console.WriteLine("You have no contacts to remove!");
            return;
        }

        Console.WriteLine("Contact List: ");
        int i = 0;
        foreach (var contact in list)
        {
            i++;
            Console.WriteLine($"{i}. {contact}");
        }

        bool x = true;
        do
        {
            Console.Write("Choose a contact to remove: ");
            if (int.TryParse(Console.ReadLine().Trim(), out int choice))
            {
                if (choice > 0 && choice <= list.Count)
                {
                    list.RemoveAt(choice - 1);
                }
                else
                {
                    Console.WriteLine("Invalid input!");
                }
                Console.WriteLine("Would you like to remove another contact? (y/n)");
                string choice2 = Console.ReadLine().Trim().ToLower();
                if (choice2 == "y")
                {
                    continue;
                }
                else
                {
                    x = false;
                }
            }
            else
            {
                Console.WriteLine("Invalid input!");
            }
        } while (x == true);
    }

    public void PrintContacts(List<Contact> list)
    {
        if (list.Count == 0)
        {
            Console.WriteLine("You have no contacts to remove!");
            return;
        }

        foreach (var contact in list)
        {
            Console.WriteLine(contact);
        }
    }

    public void FindContact(List<Contact> list)
    {
        if (list.Count == 0)
        {
            Console.WriteLine("You have no contacts!");
            return;
        }

        Console.Write("Which contact would you like to find?: ");
        string choice = Console.ReadLine().Trim();

        Contact found = null;

        foreach (var contact in list)
        {
            if (contact.Name == choice)
            {
                found = contact;
                break;
            }
        }

        if (found == null)
        {
            Console.WriteLine("Contact not found.");
        }
        else
        {
            Console.WriteLine($"Found: {found}");
        }
    }

    public void EditContact(List<Contact> list)
    {
        if (list.Count == 0)
        {
            Console.WriteLine("You have no contacts to remove!");
            return;
        }

        int i = 0;
        foreach (var contact in list)
        {
            i++;
            Console.WriteLine($"#{i}: {contact}");
        }

        bool x = true;
        do
        {
            Console.Write($"Which contact would you like to change (1-{list.Count}): ");
            if (int.TryParse(Console.ReadLine().Trim(), out int i2))
            {
                if (i2 < 1 || i2 > list.Count)
                {
                    Console.WriteLine("Invalid contact number!");
                    continue;
                }

                bool y = true;
                do
                {
                    Console.WriteLine("Would you like to change 1. Name or 2. Phone Number (1-2): ");

                    if (int.TryParse(Console.ReadLine().Trim(), out int index))
                    {
                        if (index == 2 || index == 1)
                        {
                            if (index == 1)
                            {
                                Console.Write("Enter new name: ");
                                string newName = Console.ReadLine().Trim();
                                list[i2 - 1].UpdateName(newName);
                                Console.WriteLine("Name updated!");
                                y = false;
                            }
                            else if (index == 2)
                            {
                                Console.Write("Enter new phone number: ");
                                string newPhone = Console.ReadLine().Trim();
                                list[i2 - 1].UpdatePhone(newPhone);
                                Console.WriteLine("Phone updated!");
                                y = false;
                            }
                            else
                            {
                                Console.WriteLine("Invalid input!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid input!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid input!");
                    }


                } while (y == true);

                bool z = true;
                do
                {
                    Console.Write("Would you like to change another contact (y/n): ");
                    string choice = Console.ReadLine().Trim().ToLower();

                    if (choice == "y")
                    {
                        z = false;
                    }
                    else if (choice == "n")
                    {
                        x = false;
                        z = false;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input!");
                    }
                } while (z == true);
            }
            else
            {
                Console.WriteLine("Invalid input!");
            }
        } while (x == true);

    }
}