namespace практика24.models
{
    public class User : Account
    {
        public string Name {get;  set;}

    public User( string login, string password, string name) : base(login, password)
        {
            name = name;
        }
    }
}
