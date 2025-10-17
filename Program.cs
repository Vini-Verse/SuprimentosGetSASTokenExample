using Suprimentos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<StorageAccountConnectionString>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("StorageAccountConnectionString");
    return new StorageAccountConnectionString(
        connectionString!, 
        configuration["StorageAccount:AccountName"]!, 
        configuration["StorageAccount:AccountKey"]!);
});
builder.Services.AddScoped<GetSASTokenRequest>();
builder.Services.AddScoped<ImportacaoImagensService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
