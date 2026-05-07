class Contact
{
    private string _name;
    private string _phone;

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }
    public string Phone
    {
        get { return _phone; }
        set { _phone = value; }
    }

    public void UpdatePhone(string newPhone)
    {
        Phone = newPhone;
    }

    public void UpdateName(string newName)
    {
        Name = newName;
    }

    public Contact(string name, string phone)
    {
        Name = name;
        Phone = phone;
    }

    public override string ToString()
    {
        return $"{Name} -> {Phone}";
    }
}