
public class AccountController
{
    private readonly UserService userService;
    private readonly AccountView accountView;

    public AccountController(
        UserService userService,
        AccountView accountView)
    {
        this.userService = userService;
        this.accountView = accountView;
    }

    public void Register()
    {
        string name = accountView.ReadName();
        string username = accountView.ReadUsername();

        if (userService.UsernameExists(username))
        {
            accountView.ShowMessage("Username already exists.");
            return;
        }

        int age = accountView.ReadAge();
        string email = accountView.ReadEmail();
        UserRole role = accountView.ReadRole();

        User newUser = new User(name, username, age, email);
        newUser.Role = role;

        userService.AddUser(newUser);

        accountView.ShowMessage("Registration successful!");
    }

    public User? Login()
    {
        string username = accountView.ReadUsername();

        User? currentUser = userService.FindUser(username);

        if (currentUser == null)
        {
            accountView.ShowMessage("User not found.");
            return null;
        }

        accountView.ShowMessage("Login successful!");

        return currentUser;
    }
}
