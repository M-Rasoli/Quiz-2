// See https://aka.ms/new-console-template for more information

using System.Threading.Channels;
using Quiz_2;
using Quiz_2.Contracts.RepositoryContracts;
using Quiz_2.Contracts.ServiceContracts;
using Quiz_2.Extensions;
using Quiz_2.Infrastructure;
using Quiz_2.Infrastructure.Repositories;
using Quiz_2.Infrastructure.TextFileRepository;
using Quiz_2.Migrations;
using Quiz_2.Services;
using Spectre.Console;





AppDbContext _context = new AppDbContext();
ICardRepository _cardRepository = new CardRepository(_context);
ITransactionRepository _transactionRepository = new TransactionRepository(_context);
ITempCodeRepository _tempCodeRepository = new TempCodeRepository();

ICardService cardService = new CardService(_cardRepository);
ITransactionService transactionService = new TransactionService(_transactionRepository, _cardRepository);
IAuthenticationService authenticationService = new AuthenticationService(_cardRepository);
ITempCodeService tempCodeService = new TempCodeService(_tempCodeRepository);

tempCodeService.GenerateCode();
Console.WriteLine("Hello, World!");


while (true)
{
    Console.Clear();

    var choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[mediumspringgreen]🔰 Select an action:[/]")
            .PageSize(10)
            .MoreChoicesText("[grey](Move up and down to reveal more actions)[/]")
            .AddChoices(new[]
            {
                "Login",
                "Exit"
            }));
    switch (choice)
    {

        case "Login":
            LoginMenu();
            break;

        case "Exit":
            AnsiConsole.MarkupLine("[red]Exiting... Goodbye![/]");
            return;

    }
}

void LoginMenu()
{
    Console.Clear();
    var cardNum = AnsiConsole.Ask<string>("Enter your [green]Card Number[/]:");
    var password = AnsiConsole.Prompt(
        new TextPrompt<string>("Enter your [green]PASSWORD[/]:")
            .PromptStyle("red")
            .Secret());

    try
    {
        authenticationService.Login(cardNum, password);
        Menu();
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
        Console.ReadKey();
        return;
    }

}

void Menu()
{
    do
    {
        Console.Clear();
        AnsiConsole.MarkupLine($"[yellow]Welcome back, {Session.LoggedInCard.CardNumber}![/]");
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[mediumspringgreen]🔰 Select an action:[/]")
                .PageSize(10)
                .MoreChoicesText("[grey](Move up and down to reveal more actions)[/]")
                .AddChoices(new[]
                {
                    "Transfer Money",
                    "View Transactions List",
                    "Change Password",

                    "Log Out"
                }));
        switch (choice)
        {
            case "Transfer Money":
                Console.Clear();
                Console.WriteLine($"{Session.LoggedInCard.CardNumber}");
                Console.Write("Enter Destination Info : ");
                string destinationCard = Console.ReadLine()!;
                try
                {
                    transactionService.CheckDestinationCard(destinationCard,Session.LoggedInCard.CardNumber);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.ReadKey();
                    break;
                }
                Console.Write("Enter the amount : ");
                float amount = float.Parse(Console.ReadLine()!);
                var destinationName = cardService.GetCardHolderName(destinationCard);
                AnsiConsole.MarkupLine($"[white]Information Of Destination Card |- {destinationName} -| [/]");
                AnsiConsole.MarkupLine($"([green]y - for ok[/] | [red]n - for Cancel[/])");
                string action = Console.ReadLine()!;
                if (action == "n")
                {
                    break;
                }
                else if (action == "y")
                {
                    tempCodeService.GenerateCode();
                    string tempCode = tempCodeService.GetTemporaryCode();
                    DateTime expireTime = DateTime.Now;

                    Console.WriteLine("(2 Min Until New Code) Please Enter Temporary Code : ");
                    string inputCode = Console.ReadLine()!;

                    bool isTwoMinutesPassed = (DateTime.Now - expireTime) >= TimeSpan.FromMinutes(2);

                    if (isTwoMinutesPassed)
                    {
                        Console.WriteLine("The code has expired.");
                        Console.ReadKey();
                        break;

                    }
                    try
                    {
                        tempCodeService.CheckTempCode(inputCode);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.ReadKey();
                        break;
                    }
                    try
                    {
                        var tran = transactionService.AddNewTransaction(Session.LoggedInCard.CardNumber,
                            destinationCard, amount);
                        AnsiConsole.MarkupLine($"[green]TransAction with ID {tran} was Successful[/]");
                        Console.ReadKey();

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.ReadKey();
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Wrong Commend");
                    Console.ReadKey();
                    break;
                }

                break;

            case "View Transactions List":
                Console.Clear();
                Console.WriteLine("Out Put :");
                var tranList = transactionService.GetTransactionByCardNumber(Session.LoggedInCard.CardNumber);
                ConsolePainter.WriteTable(tranList);
                Console.WriteLine("In Put");
                var transdesList = transactionService.GetTransactionForDestination(Session.LoggedInCard.CardNumber);
                ConsolePainter.WriteTable(transdesList);
                Console.WriteLine("Press Any Key For Back");
                Console.ReadKey();
                break;

            case "Change Password":
                Console.Write("Enter Old Password : ");
                string oldPass = Console.ReadLine()!;
                Console.WriteLine("Enter New Password : (At least 3 Character)");
                string newPass = Console.ReadLine()!;
                if (string.IsNullOrEmpty(newPass) || newPass.Length < 3)
                {
                    Console.WriteLine("Invalid New Password !");
                    Console.ReadKey();
                    break;
                }
                try
                {
                    var card = cardService.ChangePassword(Session.LoggedInCard.CardNumber, oldPass, newPass);
                    AnsiConsole.MarkupLine($"[green]{card} : Password Changed Successfully[/]");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.ReadKey();
                    break;
                }

                break;
            case "Log Out":
                return;
        }
    } while (true);
}

string TempCode2()
{
    tempCodeService.GenerateCode();
    string tempCode = tempCodeService.GetTemporaryCode();
    string inputCode = null;
    int remaining = 1 * 60;
    bool checkFlag = false;
    bool timeUp = false;

    Thread timerThread = new Thread(() =>
    {
        while (remaining > 0 && !checkFlag)
        {
            Console.Write($"\r Remaining time : {remaining / 60:D2}:{remaining % 60:D2} :");
            Thread.Sleep(1000);
            remaining--;
        }

        if (!checkFlag)
        {
            timeUp = true;
            Console.WriteLine("\n Time's up! Code expired.");
            Console.ReadKey();
        }
    });

    timerThread.Start();


    while (!timeUp && !checkFlag)
    {
        Console.WriteLine("\n(2 Min Until New Code) Please Enter Temporary Code : ");
        inputCode = Console.ReadLine()!;

        if (inputCode == tempCode)
        {
            checkFlag = true;
            Console.WriteLine("\n Done !");
            Console.ReadKey();
            break;
        }
        else
        {
            Console.WriteLine("Incorrect code. Try again.");
            Console.ReadKey();
        }
    }

    if (timeUp && !checkFlag)
    {
        Console.WriteLine("\n Time ended. Please request a new code.");
        Console.ReadKey();
        TempCode2();
    }

    return inputCode ?? "0";
}

string TempCode()
{
    tempCodeService.GenerateCode();
    string tempCode = tempCodeService.GetTemporaryCode();
    DateTime expireTime = DateTime.Now;

    bool isTwoMinutesPassed = (DateTime.Now - expireTime) >= TimeSpan.FromMinutes(2);

    if (isTwoMinutesPassed)
    {
        Console.WriteLine("Expired code");
    }

    return tempCode;
}