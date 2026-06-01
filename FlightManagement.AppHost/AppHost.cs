var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
                 .WithDataVolume();

var database = sql.AddDatabase("FlightManagementDb");

builder.AddProject<Projects.FlightManagement_Api>("flightmanagement-api")
       .WithReference(database)
       .WaitFor(database)
       .WithHttpHealthCheck("/health");

builder.Build().Run();