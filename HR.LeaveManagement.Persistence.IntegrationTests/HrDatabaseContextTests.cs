using HR.LeaveManagement.Persistence.DatabaseContext;
using HR.LeaveManagment.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace HR.LeaveManagement.Persistence.IntegrationTests
{
    public class HrDatabaseContextTests
    {
        public readonly SqliteConnection _connection;
        private HrDatabaseContext _db;

        public HrDatabaseContextTests()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<HrDatabaseContext>().UseSqlite(_connection).Options;
            
            _db = new HrDatabaseContext(options);
            _db.Database.EnsureCreated();
        }

        [Fact]
        public async Task SaveChanges_DateCreatedAndModifiedAsync()
        {
            var leavetype = new LeaveType
            {
                Name = "Test",
                DefaultDayes = 5
            };

            _db.LeaveTypes.Add(leavetype);
            await _db.SaveChangesAsync();

            leavetype.DateCreated.ShouldNotBeNull();
            leavetype.DateModified.ShouldNotBeNull();
        }

        public void Dispose() { _db.Dispose(); _connection.Dispose(); }
    }
}