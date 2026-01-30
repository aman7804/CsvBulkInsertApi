using System.Globalization;
using AutoMapper;
using CsvBulkInsertApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CsvBulkInsertApi
{
    public class Utils
    {
        private readonly IMapper _mapper;
        private readonly MyDbContext _context;

        public Utils(IMapper mapper, MyDbContext context)
        {
            _mapper = mapper;
            _context = context;
        }
        public void ReadCsvData(string filePath)
        {
            var batchSize = 5000;
            //var counter = 0;
            var batch = new List<PersonFromCsv>(batchSize);

            using var reader = new StreamReader(filePath);
            using var csv = new CsvHelper.CsvReader(reader, CultureInfo.InvariantCulture);

            foreach (var record in csv.GetRecords<PersonFromCsv>())
            {
                batch.Add(record);

                if (batch.Count == batchSize)
                {
                    //counter++; // your SqlBulkCopy method
                    BulkInsert(batch);
                    batch.Clear();      // free memory
                }
            }

            //counter *= batchSize;

            // insert remaining records
            if (batch.Count > 0)
            {
                //counter += batch.Count;
                BulkInsert(batch);
            }
        }

        public void BulkInsert(List<PersonFromCsv> batch)
        {
            var entities = _mapper.Map<List<Person>>(batch);

            _context.ChangeTracker.AutoDetectChangesEnabled = false;

            _context.Persons.AddRange(entities);
            _context.SaveChanges();

            _context.ChangeTracker.Clear(); // VERY IMPORTANT
        }

    }
}
