$connectionString = "Server=localhost,1432;Database=CrudTestDb;User Id=sa;Password=Your_strong_Password123;TrustServerCertificate=True;"

dotnet ef dbcontext scaffold `
  "$connectionString" `
  Microsoft.EntityFrameworkCore.SqlServer `
  --project src/CrudTest.Infrastructure/CrudTest.Infrastructure.csproj `
  --startup-project src/CrudTest.Api/CrudTest.Api.csproj `
  --context CatalogDbContext `
  --context-dir Persistence `
  --output-dir Persistence/Entities `
  --use-database-names `
  --force