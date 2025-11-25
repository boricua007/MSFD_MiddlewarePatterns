var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpLogging(logging =>
{
    logging.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.All;
    logging.RequestBodyLogLimit = 4096;
    logging.ResponseBodyLogLimit = 4096;
});

builder.Services.AddAuthentication(); 
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure exception handling middleware
if(!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
else
{
    app.UseDeveloperExceptionPage();
}


app.UseAuthentication();
app.UseAuthorization();
app.UseHttpLogging();

// Middleware to log request path and response status
app.Use(async(context, next) =>
{
    Console.WriteLine($"Request Path: {context.Request.Path}");
    await next();
    Console.WriteLine($"Response Status Code: {context.Response.StatusCode}");
});


// Middleware to track request duration
app.Use(async(context, next) =>
{
    var startTime = DateTime.UtcNow;
    Console.WriteLine($"Start Time: {startTime}");
    
    await next.Invoke();

    var duration = DateTime.UtcNow - startTime;
    Console.WriteLine($"Response Time: {duration.TotalMilliseconds} ms");
});



app.MapGet("/", () => "ASP.NET Core Middleware Course:: Daisy Allen!");

app.Run();
