using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Results;
using BStorm.Tools.Database;
using Sample.Domain.Entities;
using System.Data;
using System.Data.Common;

namespace Sample.Domain.Commands
{
    public class AddTrackCommand : ICommandDefinition
    {
        public string Name { get; }
        public DataTable Spots { get; }
        public AddTrackCommand(string name, IEnumerable<Coordonnee> spots)
        {
            Name = name;
            Spots = ToTable(spots);
        }

        private DataTable ToTable(IEnumerable<Coordonnee> spots)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Longitude", typeof(decimal));
            table.Columns.Add("Latitude", typeof(decimal));

            foreach (Coordonnee spot in spots)
            {
                table.Rows.Add(spot.Longitude, spot.Latitude);
            }

            return table;
        }
    }

    public class AddTrackCommandHandler(DbConnection _dbConnection) : ICommandHandler<AddTrackCommand>
    {
        public ICqsResult Execute(AddTrackCommand command)
        {
            _dbConnection.Open();

            try
            {
                _dbConnection.ExecuteNonQuery("SP_AddTrack", true, command);
                return ICqsResult.Success();
            }
            catch (Exception ex)
            {
                return ICqsResult.Failure(ex.Message, ex);
            }


        }

        
    }
}
