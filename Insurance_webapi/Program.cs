

using Microsoft.AspNetCore.Authentication.JwtBearer;

using Microsoft.EntityFrameworkCore;

using Microsoft.IdentityModel.Tokens;

using Microsoft.OpenApi.Models;

using System.Text;

using Insurance_webapi.Data;

using Insurance_webapi.Interface;

using Insurance_webapi.Repo;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllersWithViews();

builder.Services.AddControllers()

   .AddJsonOptions(options =>

       options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve);

// Configure DbContext with SQL Server

builder.Services.AddDbContext<ApplicationDbContext>(options =>

   options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Dependency Injection for Repository

//builder.Services.AddScoped<IClaimPolicyRepository, ClaimPolicyRepository>();

builder.Services.AddScoped<IAdminRepository, AdminRepository>();

builder.Services.AddScoped<IAuthRepository, AuthRepository>();

builder.Services.AddScoped<IClaimModelRepository, ClaimModelRepository>();

builder.Services.AddScoped<IHelpDeskRepository, HelpDeskRepository>();

builder.Services.AddScoped<IPolicyModelRepository, PolicyModelRepository>();

builder.Services.AddScoped<IUserRepository, UserRepository>();

// Configure JWT Authentication

builder.Services.AddAuthentication(options =>

{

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

        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],

        ValidAudience = builder.Configuration["JwtSettings:Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]))

    };

});

// Configure CORS

builder.Services.AddCors(options =>

{

    options.AddPolicy("AllowAll", builder =>

    {

        builder.AllowAnyOrigin()

               .AllowAnyMethod()

               .AllowAnyHeader();

    });

});

builder.Services.AddSwaggerGen(c =>

{

    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Your API", Version = "v1" });


    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme

    {

        Description = @"JWT Authorization header using the Bearer scheme. \r\n\r\n

         Enter 'Bearer' [space] and then your token in the text input below.

         \r\n\r\nExample: 'Bearer 12345abcdef'",

        Name = "Authorization",

        In = ParameterLocation.Header,

        Type = SecuritySchemeType.ApiKey,

        Scheme = "Bearer"

    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement()

   {

       {

           new OpenApiSecurityScheme

           {

               Reference = new OpenApiReference

               {

                   Type = ReferenceType.SecurityScheme,

                   Id = "Bearer"

               },

               Scheme = "oauth2",

               Name = "Bearer",

               In = ParameterLocation.Header,

           },

           new List<string>()

       }

   });

});

builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())

{

    app.UseDeveloperExceptionPage();

    app.UseSwagger();

    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Claims API v1"));

}

else

{

    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();

}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

// Enable CORS

app.UseCors("AllowAll");

// Enable Authentication & Authorization

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(

   name: "default",

   pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

