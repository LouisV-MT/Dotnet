using System;
public class Person
{
    private string _name;
    private int _age;
    private string _city;

    public string Name
    {
        get { return _name; }
        set
        {
            if (value.Length <2 || value.Length > 100 || value.Contains(";"))
            {
                throw new ArgumentException("Invalid Name");
                

            }
            _name = value;
        }

    }
    public int Age
    {
        get { return _age; }
        set
        {
            if (value < 0 || value > 150)
            {
                throw new ArgumentException("Invalid Age");
            }
            _age = value;
        }
    }
    public string City
    {
        get { return _city; }
        set
        {
            if (value.Length < 2 || value.Length > 100 || value.Contains(";"))
            {
                throw new ArgumentException("Invalid City");
            }
            _city = value;
        }
    }

    public override string ToString()
    {
        return $"{Name} is {Age} from {City}";
    }
}
