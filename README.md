# MSFD ASP.NET Core Middleware App

.NET 9.0 Web Application demonstrating middleware patterns, HTTP logging, authentication, authorization, and request/response processing for the Microsoft Full Stack Developer certification.

## Quick Start

```powershell
dotnet run
```

# Navigate to http://localhost:5000 or https://localhost:5001
# Check console output for request/response logging

## Features

✅ **HTTP Logging** - Comprehensive request/response logging with configurable limits  
✅ **Authentication & Authorization** - Security middleware configuration  
✅ **Custom Middleware** - Request path tracking and response status logging  
✅ **Performance Monitoring** - Request duration tracking in milliseconds  
✅ **Exception Handling** - Environment-specific error handling (Dev/Production)  
✅ **Educational Design** - Clear demonstration of ASP.NET Core middleware pipeline  

**Tech Stack:** .NET 9.0 • ASP.NET Core • HTTP Logging • Middleware Pipeline • Authentication • Authorization

## Middleware Pipeline

| Middleware | Purpose | Implementation | Benefit |
|-----------|---------|----------------|---------|
| HTTP Logging | Request/Response logging | Built-in service | Monitor traffic |
| Exception Handler | Error management | Environment-based | User-friendly errors |
| Authentication | Identity verification | Built-in service | Secure endpoints |
| Authorization | Access control | Built-in service | Role-based security |
| Custom Logging | Path/Status tracking | Custom middleware | Request monitoring |
| Duration Tracking | Performance metrics | Custom middleware | Response time analysis |

## Middleware Examples

### Request Path Logging

```csharp
app.Use(async(context, next) =>
{
    Console.WriteLine($"Request Path: {context.Request.Path}");
    await next();
    Console.WriteLine($"Response Status Code: {context.Response.StatusCode}");
});
```

✓ Logs incoming request paths and outgoing status codes

### Performance Monitoring

```csharp
app.Use(async(context, next) =>
{
    var startTime = DateTime.UtcNow;
    Console.WriteLine($"Start Time: {startTime}");
    
    await next.Invoke();

    var duration = DateTime.UtcNow - startTime;
    Console.WriteLine($"Response Time: {duration.TotalMilliseconds} ms");
});
```

✓ Tracks request processing duration for performance analysis

### HTTP Logging Configuration

```csharp
builder.Services.AddHttpLogging(logging =>
{
    logging.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.All;
    logging.RequestBodyLogLimit = 4096;
    logging.ResponseBodyLogLimit = 4096;
});
```

✓ Captures complete request/response data with size limits

## Sample Output

```
Request Path: /
Start Time: 11/25/2025 10:30:45 AM
Response Status Code: 200
Response Time: 12.34 ms
```

**Note:** All requests are logged with path, timestamp, status code, and duration for comprehensive monitoring.

## Application Structure

```csharp
var builder = WebApplication.CreateBuilder(args);

// Service Configuration
builder.Services.AddHttpLogging(/* configuration */);
builder.Services.AddAuthentication(); 
builder.Services.AddAuthorization();

var app = builder.Build();

// Middleware Pipeline
app.UseExceptionHandler(/* production */);
app.UseDeveloperExceptionPage(/* development */);
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpLogging();
app.Use(/* custom middleware */);
app.MapGet("/", /* endpoint */);

app.Run();
```

## Code Structure Demonstrated

```csharp
// Environment-specific exception handling
if(!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
else
{
    app.UseDeveloperExceptionPage();
}

// Authentication and Authorization middleware
app.UseAuthentication();
app.UseAuthorization();

// HTTP Logging middleware
app.UseHttpLogging();

// Custom middleware for request/response logging
app.Use(async(context, next) =>
{
    Console.WriteLine($"Request Path: {context.Request.Path}");
    await next();
    Console.WriteLine($"Response Status Code: {context.Response.StatusCode}");
});

// Performance tracking middleware
app.Use(async(context, next) =>
{
    var startTime = DateTime.UtcNow;
    await next.Invoke();
    var duration = DateTime.UtcNow - startTime;
    Console.WriteLine($"Response Time: {duration.TotalMilliseconds} ms");
});
```

## Learning Objectives

• **Middleware Pipeline:** Understanding ASP.NET Core request processing flow  
• **HTTP Logging:** Implementing comprehensive request/response logging  
• **Security Middleware:** Configuring authentication and authorization  
• **Custom Middleware:** Building custom request processing components  
• **Performance Monitoring:** Tracking request duration and response times  
• **MSFD Certification:** Demonstrates ASP.NET Core competencies for Microsoft Full Stack Developer track  

## Project Structure

```
MSFD_MyAspNetCoreApp/
├── Program.cs                              # Main application with middleware configuration
├── MSFD_MyAspNetCoreApp.csproj            # Project configuration
├── MSFD_MyAspNetCoreApp.sln               # Solution file
├── appsettings.json                        # Application configuration
├── appsettings.Development.json            # Development environment settings
├── Properties/
│   └── launchSettings.json                 # Launch configuration
├── bin/                                    # Compiled binaries
├── obj/                                    # Build artifacts
└── README.md                               # This file
```

## Development Workflow

1. **Start the Application:** `dotnet run`
2. **Study Middleware Patterns:**
   • Observe middleware execution order
   • See HTTP logging in action
   • Review custom middleware implementation
3. **Experiment with Middleware:**
   • Add custom middleware components
   • Modify logging configuration
   • Test authentication/authorization flows

## Getting Started

1. Clone or download the project
2. Navigate to project directory: `cd MSFD_MyAspNetCoreApp`
3. Restore dependencies: `dotnet restore`
4. Run the application: `dotnet run`
5. Study the middleware implementation:
   • Access http://localhost:5000 or https://localhost:5001
   • Check console output for request/response logs
   • Review middleware execution sequence in code
   • Experiment with different endpoints

## Key Concepts Demonstrated

• **Middleware Order:** Understanding the critical sequence of middleware execution  
• **Request Pipeline:** Building a comprehensive request processing pipeline  
• **Logging Strategy:** Implementing multi-level logging for monitoring  
• **Security First:** Configuring authentication and authorization middleware  
• **Environment Awareness:** Different behavior for development vs production  

---

.NET 9.0 Web Application built for the Microsoft Back-End Development course as part of the Full-Stack Certification track. This app demonstrates ASP.NET Core middleware patterns essential for building secure, performant, and maintainable web applications, demonstrating middleware patterns, HTTP logging, authentication, authorization, and request/response processing for the Microsoft Full Stack Developer certification.



**Author:** Daisy Allen  
**Course:** Microsoft Full Stack Developer Certification  
**Framework:** .NET 9.0 ASP.NET Core  
**Focus:** Middleware Pipeline & HTTP Request Processing
