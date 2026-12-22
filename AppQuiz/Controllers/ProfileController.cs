
public class ProfileController
{
    private readonly UserService userService;
    private readonly ProfileView profileView;

    public ProfileController(
        UserService userService,
        ProfileView profileView)
    {
        this.userService = userService;
        this.profileView = profileView;
    }

    public void ProfileMenu(string username)
    {
        User? currentUser = userService.FindUser(username);

        if (currentUser == null)
        {
            Console.WriteLine("User not found.");
            return;
        }

        while (true)
        {
            profileView.ShowProfileMenu();

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Enter a valid number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    profileView.ShowProfile(currentUser);
                    break;

                case 2:
                    EditProfile(currentUser);
                    break;

                case 3:
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    private void EditProfile(User user)
    {
        profileView.EditProfile(user, userService);
    }
}
