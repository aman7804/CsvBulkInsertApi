using System.Globalization;
using CsvBulkInsertApi;
using CsvHelper;
using FastMember;
using Microsoft.Data.SqlClient;

public class Utils
{
    private readonly MyDbContext _context;
    private readonly IConfiguration _config;

    public Utils(MyDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public void ReadCsvAndBulkInsert(string path)
    {
        using var connection = new SqlConnection(_config.GetConnectionString("Default"));
        connection.Open();

        using var bulkCopy = new SqlBulkCopy(connection)
        {
            DestinationTableName = "Persons",
            BatchSize = 5000
        };

        bulkCopy.ColumnMappings.Add("Name", "Name");
        bulkCopy.ColumnMappings.Add("Age", "Age");
        bulkCopy.ColumnMappings.Add("City", "City");

        using var objectReader = ObjectReader.Create(ReadCsvStream(path), "Name", "Age", "City");

        bulkCopy.WriteToServer(objectReader);
    }

    private IEnumerable<PersonFromCsv> ReadCsvStream(string path)
    {
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        foreach (var record in csv.GetRecords<PersonFromCsv>())
            yield return record;
    }
}
