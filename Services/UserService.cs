public class UserService
{
    private readonly MyContext _myContext;

    public UserService(MyContext myContext)
    {
        _myContext = myContext;
    }

    // Add user-related methods here
    public void AddUser(User user)
    {
        _myContext.Users.Add(user);
    }

    public User GetUserById(int id)
    {
        return _myContext.Users.Find(id);
    }
}