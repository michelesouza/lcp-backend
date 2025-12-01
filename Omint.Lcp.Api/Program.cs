using Omint.Lcp.Api.Repositorios.Interfaces;
using Omint.Lcp.Repositorios;
using Omint.Lcp.Services.Jwt;
using Omint.Lcp.Services.Jwt.Interfaces;
using Omint.Lcp.Services.O4d;
using Omint.Lcp.Services.O4d.Interfaces;
using Omint.Lcp.Utils.Constantes;
using Omint.Lcp.Utils.Extensions.Startup;
using Omint.Lcp.Utils.Filters;
using Omint.Lcp.Utils.Http;
using Omint.Lcp.Utils.Http.Interfaces;
using Omint.Lcp.Utils.Middlewares;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Default logger
builder.Host.AdicionarLog(builder.Services, builder.Configuration);

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy(Cors_Constantes.NOME_CORS_POLICY,
        policy =>
        {
            policy.WithOrigins(Cors_Constantes.GetOriginsCorsPermitidas(builder.Configuration))
              .SetIsOriginAllowedToAllowWildcardSubdomains()
              .WithMethods(Cors_Constantes.CORS_METODOS_PERMITIDOS)
              .AllowAnyHeader();
        });
});

// Add services to the container.
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();

// Utils/Services
builder.Services.AddSingleton<VariaveisAmbiente>();
builder.Services.AddScoped<IRequisicaoAtual, RequisicaoAtual>();
builder.Services.AddScoped<IO4dGatewayOptionsFactory, O4dGatewayOptionsFactory>();
builder.Services.AddScoped<IGeradorTokenJwtService, GeradorTokenJwtService>();

// Repositórios
builder.Services.AddScoped<ILoteRepo, LoteRepo>();
builder.Services.AddScoped<IGuiaRepo, GuiaRepo>();

builder.Services.AddControllers();
//builder.Services.AddControllers(options =>
//{
//    // add filtro para decorar requisições com o usuário logado
//    options.Filters.Add(typeof(AdicionaDadosUsuarioFilter));

//    // add model state validator
//    options.Filters.Add(typeof(ValidacaoModelStateFilter));
//});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.IncludeXmlComments(GetXmlCommentsPath(), includeControllerXmlComments: true);
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Omint.Lcp"));


app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseRouting();

app.UseCors(Cors_Constantes.NOME_CORS_POLICY);

//app.UseAuthorization();
//app.UseAuthentication();

app.MapControllers();

app.Run();


#region M�todos privados

static string GetXmlCommentsPath()
{
    var basePath = AppContext.BaseDirectory;
    var assemblyName = Assembly.GetEntryAssembly()!.GetName().Name;
    var fileName = Path.GetFileName(assemblyName + ".xml");
    return Path.Combine(basePath, fileName);
}

#endregion
