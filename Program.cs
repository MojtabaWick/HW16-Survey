using HW16.Entities;
using HW16.Enums;
using HW16.Services;

var userService = new UserService();
var surveyService = new SurveyService();
var voteService = new VoteService();

Main();
void Main()
{
    try
    {
        Console.Clear();
        Console.WriteLine("=== Survey System ===");
        Console.Write("Username: ");
        var username = Console.ReadLine();
        Console.Write("Password: ");
        var password = Console.ReadLine();

        var user = userService.Login(username, password);
        if (user == null)
        {
            throw new Exception("user not found.");
        }

        if (user.Role == RoleEnum.Admin)
            AdminMenu(user);
        else
            UserMenu(user);

    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
        Console.ReadKey();
        Main();
    }
   
}

void AdminMenu(User user)
{
    try
    {
        Console.Clear();
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== Admin Panel ({user.Username}) ===");
            Console.WriteLine("1. Create Survey");
            Console.WriteLine("2. Add Question to Survey");
            Console.WriteLine("3. Show All Surveys");
            Console.WriteLine("4. Delete Survey");
            Console.WriteLine("0. LogOut");

            Console.Write("Choose: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter survey title: ");
                    var title = Console.ReadLine();
                    surveyService.CreateSurvey(title, user.Id);
                    Console.WriteLine("Survey created!");
                    Console.ReadKey();
                    break;

                case "2":
                    var surveys = surveyService.GetAllSurveys();
                    foreach (var s in surveys)
                    {
                        Console.WriteLine($"{s.Id}. {s.Title}");
                    }

                    Console.Write("Select survey id: ");
                    int sId = int.Parse(Console.ReadLine());
                    Console.Write("Question text: ");
                    var qText = Console.ReadLine();
                    Console.Write("Options (comma separated): ");
                    var opts = Console.ReadLine().Split(',').Select(x => x.Trim()).ToList();
                    surveyService.AddQuestion(sId, qText, opts);
                    Console.WriteLine("Question added!");
                    Console.ReadKey();
                    break;

                case "3":
                    var all = surveyService.GetAllSurveys();
                    foreach (var s in all)
                    {
                        Console.WriteLine($"\nSurvey {s.Id}: {s.Title} (by {s.CreatorUsername} ({s.VotesCount} Votes)");
                        foreach (var q in s.Questions)
                        {
                            Console.WriteLine($"  Q: {q.Text}");
                            foreach (var o in q.Options)
                            {
                                Console.WriteLine($"    - {o.Text} ({o.VoteCount} votes) " +
                                    $"{(q.QVotesCount == 0 ? 0 : (o.VoteCount * 100 / q.QVotesCount))}%");
                            }

                        }
                    }
                    Console.ReadKey();
                    break;

                case "4":
                    Console.Write("Enter survey id to delete: ");
                    int del = int.Parse(Console.ReadLine());
                    surveyService.DeleteSurvey(del);
                    Console.WriteLine("Deleted!");
                    Console.ReadKey();
                    break;

                case "0":
                    user = new User();
                    Main();
                    return;
            }
        }

    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
        Console.ReadKey();
        AdminMenu(user);
    }
  
}

void UserMenu(User user)
{
    try
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== User Panel ({user.Username}) ===");
            Console.WriteLine("1. View Surveys");
            Console.WriteLine("2. Vote in Survey");
            Console.WriteLine("0. LogOut");
            Console.Write("Choose: ");
            var ch = Console.ReadLine();

            switch (ch)
            {
                case "1":
                    var all = surveyService.GetAllSurveys();
                    foreach (var s in all)
                    {
                        Console.WriteLine($"{s.Id}. {s.Title}");
                    }
                    Console.ReadKey();
                    break;

                case "2":
                    Console.Write("Enter survey id: ");
                    int sid = int.Parse(Console.ReadLine());

                    if (voteService.HasUserVoted(user.Id, sid))
                    {
                        Console.WriteLine("You already voted in this survey!");
                        Console.ReadKey();
                        break;
                    }

                    var survey = surveyService.GetSurveyById(sid);
                    foreach (var q in survey.Questions)
                    {
                        Console.WriteLine($"\nQ: {q.Text}");
                        foreach (var o in q.Options)
                        {
                            Console.WriteLine($"{o.Id}. {o.Text}");
                        }
                        Console.Write("Your option id: ");
                        int oid = int.Parse(Console.ReadLine());
                        voteService.AddVote(user.Id, survey.Id, q.Id, oid);
                    }

                    Console.WriteLine("Vote submitted!");
                    Console.ReadKey();
                    break;

                case "0":
                    user = new User();
                    Main();
                    return;
            }
        }
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
        Console.ReadKey();
        UserMenu(user);
    }
   
}
