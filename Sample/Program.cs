
using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Results;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Sample.Domain.Commands;
using Sample.Domain.Entities;
using System.Data.Common;

namespace Sample;

class Program
{
    static void Main(string[] args)
    {
        const string CONNECTION_STRING = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SampleDatabase;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        IServiceCollection services = new ServiceCollection();
        services.AddTransient<DbConnection>(sp => new SqlConnection(CONNECTION_STRING));
        services.AddScoped<ICommandHandler<AddTrackCommand>, AddTrackCommandHandler>();

        IServiceProvider serviceProvider = services.BuildServiceProvider();

        ICommandHandler<AddTrackCommand> handler = serviceProvider.GetRequiredService<ICommandHandler<AddTrackCommand>>();

        ICqsResult result = handler.Execute(new AddTrackCommand("Test Track 01", [new Coordonnee(12.5M, 13.8M), new Coordonnee(12.6M, 13.7M), new Coordonnee(12.5M, 13.8M)]));

        if (result.IsFailure)
            Console.WriteLine(result.ErrorMessage);
    }
}
