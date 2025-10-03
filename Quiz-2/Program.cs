// See https://aka.ms/new-console-template for more information

using Quiz_2;
using Quiz_2.Contracts.RepositoryContracts;
using Quiz_2.Contracts.ServiceContracts;
using Quiz_2.Extensions;
using Quiz_2.Infrastructure;
using Quiz_2.Infrastructure.Repositories;
using Quiz_2.Services;
using Spectre.Console;

Console.WriteLine("Hello, World!");
AppDbContext _context = new AppDbContext();
ICardRepository _cardRepository = new CardRepository(_context);
ITransactionRepository _transactionRepository = new TransactionRepository(_context);

ICardService cardService = new CardService(_cardRepository);
ITransactionService transactionService = new TransactionService(_transactionRepository, _cardRepository);
IAuthenticationService authenticationService = new AuthenticationService(_cardRepository);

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

                    "Log Out"
                }));
        switch (choice)
        {
            case "Transfer Money":
                Console.Clear();
                Console.WriteLine($"{Session.LoggedInCard.CardNumber}");
                Console.Write("Enter Destination Info : ");
                string destinationCard = Console.ReadLine()!;
                Console.Write("Enter the amount : ");
                float amount =float.Parse(Console.ReadLine()!);
                try
                {
                    var tran = transactionService.AddNewTransaction(Session.LoggedInCard.CardNumber, destinationCard,amount);
                    AnsiConsole.MarkupLine($"[green]TransAction with ID {tran} was Successful[/]");
                    Console.ReadKey();

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.ReadKey();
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
            case "Log Out":
                return;
        }
    } while (true);
}