using Microsoft.EntityFrameworkCore;
using DataAccess;
using NecoWebApiCore.Helper;
using Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;
using Hubs;
using StockApiGTC.Middlewares;
using Variables;

//var connectionString = Environment.GetEnvironmentVariable("STOCK_TRADING_DB_CONNECTION")
//    ?? 
//    null;

var builder = WebApplication.CreateBuilder(args);

//if (connectionString != null)
//{
//    builder.Services.AddDbContext<GTCDbContext>(options =>
//    options.UseSqlServer(connectionString));
//}
//else
//{
//builder.Services.AddDbContext<GTCDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("GTCDbContext") ?? throw new InvalidOperationException("Connection string 'StockTradingCoreContext' not found.")));
builder.Services.AddDbContext<GTCDbContext>(options =>
	options.UseSqlServer(
		builder.Configuration.GetConnectionString("GTCDbContext") ?? throw new InvalidOperationException("Connection string 'GTCDbContext' not found."),
		sqlOptions =>
		{
			if (!builder.Environment.IsDevelopment())
			{
				sqlOptions.EnableRetryOnFailure(
					maxRetryCount: 5,
					maxRetryDelay: TimeSpan.FromSeconds(30),
					errorNumbersToAdd: null);
			}
		}
	));

//}

builder.Services.AddSignalR();

builder.Services.AddSwaggerGen(opt =>
{
	opt.SwaggerDoc("v1", new OpenApiInfo { Title = "GTC API", Version = "v1" });

	//opt.SchemaFilter<EnumSchemaFilter>(); // Show Enum values in Schemas

	opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		In = ParameterLocation.Header,
		Description = "Please enter token",
		Name = "Authorization",
		Type = SecuritySchemeType.Http,
		BearerFormat = "JWT",
		Scheme = "bearer"
	});
	opt.AddSecurityRequirement(new OpenApiSecurityRequirement
		{
			{
				new OpenApiSecurityScheme
				{
					Reference = new OpenApiReference
					{
						Type=ReferenceType.SecurityScheme,
						Id="Bearer"
					}
				},
				Array.Empty<string>()
			}
		});

	opt.UseInlineDefinitionsForEnums();
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateLifetime = true,
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!)),
			ValidateIssuerSigningKey = true,
			ValidIssuer = builder.Configuration["Jwt:Issuer"],
			ValidAudience = builder.Configuration["Jwt:Audience"],
		};
	});

builder.Services.AddControllers();

builder.Services.AddScoped<JwtService>();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddCors(p => p.AddPolicy("corsApp", builder =>
{
	//builder.WithOrigins("http://localhost:8080").WithMethods("GET", "POST").AllowAnyHeader().AllowCredentials();
	//builder.WithOrigins("http://192.168.1.35:8080").WithMethods("GET", "POST").AllowAnyHeader().AllowCredentials();
	//builder.WithOrigins("*").AllowAnyMethod().AllowAnyHeader();
	builder.SetIsOriginAllowed(_ => true).WithMethods("GET", "POST").AllowAnyHeader().AllowCredentials();
}));

builder.DInjectionConf(options =>
	   builder.Configuration.Bind(options)
   //builder.Services.Configure<MyAppSetting>(options => builder.Configuration.GetSection("MyAppSetting").Bind(options))
   );

//https
//builder.Services.AddHttpsRedirection(options =>
//{
//    options.RedirectStatusCode = (int)System.Net.HttpStatusCode.TemporaryRedirect;
//    options.HttpsPort = 443;
//});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error");
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
	c.SwaggerEndpoint("/swagger/v1/swagger.json", "GTC API v1");
});

app.MapGet("/", context =>
{
	context.Response.Redirect("/swagger");
	return Task.CompletedTask;
});

//app.UseHttpsRedirection();

app.UseCors("corsApp");


app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<AdminMiddleware>();

//app.UseEndpoints(x =>
//{
//    _ = x.MapHub<TradeHub>("/Hub/TradeHub");
//});

app.MapHub<TradeHub>("/TradeHub");
app.MapHub<TicketsHub>("/TicketsHub");
app.MapHub<StoreHub>("/StoreHub");



app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}"
	);


// For Automatically Databse Creatiion/Migration in ServerSide
// موقتاً کامنت شد تا migration از طریق Package Manager Console اجرا شود
//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<GTCDbContext>();
//    db.Database.Migrate();
//}

app.MapGet("/debug-cs", (IConfiguration config) =>
	config.GetConnectionString("GTCDbContext") ?? "NULL - not found!");


app.Run();
