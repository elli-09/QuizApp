public class AdminController
{
    private readonly UserService userService;
    private readonly QuizService quizService;
    private readonly AdminView adminView;

    public AdminController(
        UserService userService,
        QuizService quizService,
        AdminView adminView)
    {
        this.userService = userService;
        this.quizService = quizService;
        this.adminView = adminView;
    }

    public void AdminMenu()
    {
        while (true)
        {
            adminView.ShowMenu();

            int choice = adminView.ReadChoice();

            switch (choice)
            {
                case 1:
                    ViewUsers();
                    break;

                case 2:
                    AddUser();
                    break;

                case 3:
                    RemoveUser();
                    break;

                case 4:
                    ManageQuizzes();
                    break;

                case 5:
                    return;

                default:
                    adminView.ShowMessage("Invalid choice.");
                    break;
            }
        }
    }

    private void ViewUsers()
    {
        List<User> users = userService.GetAllUsers();

        if (users.Count == 0)
        {
            adminView.ShowMessage("No users found.");
            return;
        }

        adminView.ShowUsers(users);
    }

    private void AddUser()
    {
        string name = adminView.ReadRequiredText("Enter name: ");
        string username = adminView.ReadRequiredText("Enter username: ");
        int age = adminView.ReadAge();
        string email = adminView.ReadRequiredText("Enter email: ");
        UserRole role = adminView.ReadUserRole();

        User user = new User
        {
            Name = name,
            Username = username,
            Age = age,
            Email = email,
            Role = role
        };

        bool added = userService.AddUser(user);

        if (added)
        {
            adminView.ShowMessage("User added successfully.");
        }
        else
        {
            adminView.ShowMessage("That username already exists.");
        }
    }

    private void RemoveUser()
    {
        string username = adminView.ReadRequiredText(
            "Enter the username to remove: ");

        bool removed = userService.DeleteUser(username);

        if (removed)
        {
            adminView.ShowMessage("User removed successfully.");
        }
        else
        {
            adminView.ShowMessage("User not found.");
        }
    }

    private void ManageQuizzes()
    {
        List<Quiz> quizzes = quizService.GetAllQuizzes();

        if (quizzes.Count == 0)
        {
            adminView.ShowMessage("No quizzes found.");
            return;
        }

        adminView.ShowQuizzes(quizzes);

        adminView.ShowMessage("1. Delete quiz");
        adminView.ShowMessage("2. Return");

        int choice = adminView.ReadChoice();

        if (choice == 1)
        {
            int quizId = adminView.ReadId("Enter quiz ID: ");

            bool deleted = quizService.DeleteQuiz(quizId);

            if (deleted)
            {
                adminView.ShowMessage("Quiz deleted successfully.");
            }
            else
            {
                adminView.ShowMessage("Quiz not found.");
            }
        }
    }
}