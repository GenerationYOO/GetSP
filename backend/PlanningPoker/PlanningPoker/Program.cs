using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using PlanningPoker.Data;
using PlanningPoker.Hubs;
using PlanningPoker.Middleware;
using PlanningPoker.Services.Auth;
using PlanningPoker.Services.Background;
using PlanningPoker.Services.Generate;
using PlanningPoker.Services.Import;
using PlanningPoker.Services.Session;
using PlanningPoker.Services.Session.InviteLinkService;
using PlanningPoker.Services.Session.SessionLifecycleService;
using PlanningPoker.Services.Session.SessionQueryService;
using PlanningPoker.Services.Session.VotingQueryService;
using PlanningPoker.Services.Session.VotingService;
using PlanningPoker.Services.YouTrack.YouTrackConnectionService;
using PlanningPoker.Services.YouTrack.YouTrackConnectionStorage;
using PlanningPoker.Services.YouTrack.YouTrackImportService;
using PlanningPoker.Services.YouTrack.YouTrackIssueService;
using PlanningPoker.Services.YouTrack.YouTrackProjectService;
using System.Net.Http.Headers;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddMemoryCache();
builder.Services.AddSignalR();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<IYouTrackConnectionService, YouTrackConnectionService>();
builder.Services.AddSingleton<IYouTrackConnectionStorage, YouTrackConnectionStorage>();
builder.Services.AddScoped<IYouTrackProjectService, YouTrackProjectService>();
builder.Services.AddScoped<IYouTrackIssueService, YouTrackIssueService>();
builder.Services.AddScoped<IYouTrackImportService, YouTrackImportService>();

builder.Services.AddScoped<IFileParser, CsvParser>();
builder.Services.AddScoped<IFileParser, ExcelParser>();
builder.Services.AddScoped<IImportService, ImportService>();

builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<ISessionLifecycleService, SessionLifecycleService>();
builder.Services.AddScoped<ISessionQueryService, SessionQueryService>();
builder.Services.AddScoped<IVotingService, VotingService>();
builder.Services.AddScoped<IVotingQueryService, VotingQueryService>();

builder.Services.AddSingleton<CodeGeneratorService>();
builder.Services.AddHostedService<RevealBackgroundService>();
builder.Services.AddSingleton<IInviteLinkService, InviteLinkService>();

builder.Services.AddHttpClient("YouTrackClient", client =>
{
    client.Timeout = TimeSpan.FromSeconds(15);

    client.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json"));
});

var jwtKey = builder.Configuration["Jwt:Key"];
var keyBytes = Encoding.UTF8.GetBytes(jwtKey!);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "PlanningPoker.Api",
            ValidateAudience = true,
            ValidAudience = "PlanningPoker.Web",
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];

                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/lobby"))
                    context.Token = accessToken;
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Введите ваш JWT токен (без слова 'Bearer')."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<LobbyHub>("/hubs/lobby");

app.Run();