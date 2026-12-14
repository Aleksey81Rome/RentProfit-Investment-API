using InvestmentReturnService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// Регистрация бизнес-логики
builder.Services.AddScoped<InvestmentCalculatorService>();
builder.Services.AddScoped<InflationClient>();
builder.Services.AddHttpClient<InflationClient>();

// Настройка HttpClient для вызова Микросервиса №1
var rentalServiceUrl = builder.Configuration["RentalService:BaseUrl"] ?? "https://localhost:7263";
builder.Services.AddHttpClient("RentalService", client =>
{
    client.BaseAddress = new Uri(rentalServiceUrl);
});

var app = builder.Build();


{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();