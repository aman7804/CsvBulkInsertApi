using System.ComponentModel.DataAnnotations;

namespace CsvBulkInsertApi
{
    public class PersonFromCsv
    {
        public string Name { get; set; } = string.Empty!;
        public int Age { get; set; }
        public string City { get; set; } = string.Empty!;
    }
}
