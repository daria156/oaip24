using практика24.models;

namespace практика24.models
{
    public class Employee : User
    {
        public Department Department { get; set; }

        public Employee(string login, string password, string name,
            Department department)
            : base(login, password, name)
        {
            Department = department;
        }
    }
}

