using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using ProductManagement.Data;
using ProductManagement.Repository;
using ProductManagement.Repository.Interfaces;
using ProductManagement.Services;
using System.Text;


var builder = WebApplication.CreateBuilder(args);


// ================================
// Add Controllers
// ================================

builder.Services.AddControllers();



// ================================
// Swagger Configuration
// ================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter JWT Token"
        });


    options.AddSecurityRequirement(document =>
    {
        var scheme = new OpenApiSecuritySchemeReference(
            "Bearer",
            document
        );

        return new OpenApiSecurityRequirement
        {
            [scheme] = []
        };
    });
});



// ================================
// Dapper Context
// ================================

builder.Services.AddSingleton<DapperContext>();



// ================================
// Repository Dependency Injection
// ================================

builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();



// ================================
// JWT Service
// ================================

builder.Services.AddScoped<JwtService>();



// ================================
// JWT Authentication
// ================================

builder.Services
.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)

.AddJwtBearer(options =>
{

    options.TokenValidationParameters =
        new TokenValidationParameters
        {

            ValidateIssuer = true,

            ValidateAudience = true,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,


            ValidIssuer =
                builder.Configuration["Jwt:Issuer"],


            ValidAudience =
                builder.Configuration["Jwt:Audience"],


            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        builder.Configuration["Jwt:Key"]!
                    )
                )

        };

});



// ================================
// Authorization
// ================================

builder.Services.AddAuthorization();



// ================================
// Build Application
// ================================

var app = builder.Build();



// ================================
// Swagger Middleware
// ================================

if (app.Environment.IsDevelopment())
{

    app.UseSwagger();

    app.UseSwaggerUI();

}



// ================================
// HTTP Pipeline
// ================================

app.UseHttpsRedirection();


// JWT Authentication must come first

app.UseAuthentication();

app.UseAuthorization();



app.MapControllers();


app.Run();