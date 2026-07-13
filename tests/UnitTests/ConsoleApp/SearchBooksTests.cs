using System.Reflection;
using Library.ApplicationCore;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using NSubstitute;

namespace UnitTests.ConsoleApp;

public class SearchBooksTests
{
    [Fact]
    public async Task SearchBooks_DisplaysAvailableMessage_WhenNoActiveLoanExists()
    {
        var app = CreateConsoleApp();
        using var input = new StringReader("Book One\n");
        using var output = new StringWriter();
        var originalIn = Console.In;
        var originalOut = Console.Out;

        try
        {
            Console.SetIn(input);
            Console.SetOut(output);

            var searchBooks = typeof(global::ConsoleApp).GetMethod("SearchBooks", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(searchBooks);

            await (Task)searchBooks.Invoke(app, null)!;
        }
        finally
        {
            Console.SetIn(originalIn);
            Console.SetOut(originalOut);
        }

        Assert.Contains("Book One is available for loan", output.ToString());
    }

    [Fact]
    public async Task SearchBooks_DisplaysOnLoanMessage_WhenBookHasActiveLoan()
    {
        var app = CreateConsoleApp();
        using var input = new StringReader("Book Seventeen\n");
        using var output = new StringWriter();
        var originalIn = Console.In;
        var originalOut = Console.Out;

        try
        {
            Console.SetIn(input);
            Console.SetOut(output);

            var searchBooks = typeof(global::ConsoleApp).GetMethod("SearchBooks", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(searchBooks);

            await (Task)searchBooks.Invoke(app, null)!;
        }
        finally
        {
            Console.SetIn(originalIn);
            Console.SetOut(originalOut);
        }

        Assert.Contains("Book Seventeen is on loan to another patron. The return due date is", output.ToString());
        Assert.Contains("2023-12-22", output.ToString());
    }

    private static global::ConsoleApp CreateConsoleApp()
    {
        var jsonDirectory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../src/Library.Console/Json"));
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JsonPaths:Authors"] = Path.Combine(jsonDirectory, "Authors.json"),
                ["JsonPaths:Books"] = Path.Combine(jsonDirectory, "Books.json"),
                ["JsonPaths:BookItems"] = Path.Combine(jsonDirectory, "BookItems.json"),
                ["JsonPaths:Patrons"] = Path.Combine(jsonDirectory, "Patrons.json"),
                ["JsonPaths:Loans"] = Path.Combine(jsonDirectory, "Loans.json")
            })
            .Build();

        var jsonData = new JsonData(configuration);
        var loanService = Substitute.For<ILoanService>();
        var patronService = Substitute.For<IPatronService>();
        var patronRepository = Substitute.For<IPatronRepository>();
        var loanRepository = Substitute.For<ILoanRepository>();

        return new ConsoleApp(loanService, patronService, patronRepository, loanRepository, jsonData);
    }
}
