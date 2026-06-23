using System.ComponentModel;
using System.Text;
using ExpenseTracker.API.Data;
using ExpenseTracker.API.Models;
using ExpenseTracker.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);
    builder.Services.AddControllers();

    var connecTionString = builder.Configuration.GetConnectionString("DefaultConnection"); 
    //Add DbContext
    builder.Services.AddDbContext<AppDbContext>(options => options
        .UseSqlServer(connecTionString)
        .UseSeeding((dbContext, _) =>
        {
            var exist = dbContext.Set<Category>().Any();
            if (!exist)
            {
                dbContext.Set<Category>().AddRange(
                    new Category{Name = "Ăn uống", Type = "Expense"},
                    new Category{Name = "Di chuyển", Type = "Expense"},
                    new Category{Name = "Lương", Type = "Income"},
                    new Category{Name = "Giải trí", Type = "Expense"}
                );
                dbContext.SaveChanges();
            }   
        })
        .UseAsyncSeeding(async(dbContext, _, cancellationToken) =>
        {
            var exist = await dbContext.Set<Category>().AnyAsync(cancellationToken);
            if (!exist)
            {
                await dbContext.Set<Category>().AddRangeAsync(
                    new Category{Name = "Ăn uống", Type = "Expense"},
                    new Category{Name = "Di chuyển", Type = "Expense"},
                    new Category{Name = "Lương", Type = "Income"},
                    new Category{Name = "Giải trí", Type = "Expense"}
                );
                await dbContext.SaveChangesAsync(cancellationToken);
            }   
        })
        );
    //Add identity
    builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireDigit = false;
    })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();
    //Add authentication
    builder.Services.AddScoped<GenerateJwt>();
    var jwtSetting = builder.Configuration.GetSection("JWT");
    var key = Encoding.UTF8.GetBytes(jwtSetting["Key"]?? throw new InvalidOperationException("JWT Key is missing in configuration"));
    builder.Services.AddAuthentication(options =>
    {
        //authenticationScheme: kiểu xác thực => Bearer
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>    
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSetting["Issuer"],
            ValidAudience = jwtSetting["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ClockSkew = TimeSpan.Zero
        };
    });
    builder.Services.AddAuthorization();

    //Add swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Description = "Paste Jwt here (have Bearer)",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });
        options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
    });

    //Add CORS
    var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
    builder.Services.AddCors(options =>
    {
        options.AddPolicy(name: MyAllowSpecificOrigins, 
                            policy =>
                            {
                                policy.WithOrigins("http://localhost:4200")
                                .AllowAnyMethod()
                                .AllowAnyHeader();
                            });
    });

    var app = builder.Build();
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }
    
    app.UseHttpsRedirection();
    app.UseCors(MyAllowSpecificOrigins);
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
    app.Run();