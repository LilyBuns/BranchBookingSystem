using Asp.Versioning;
using BranchBookingSystem.API.Configurations;
using BranchBookingSystem.Data;
using BranchBookingSystem.Data.Database;
using BranchBookingSystem.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.OpenApi;
using System;
using System.Reflection;

try
{
	var builder = WebApplication.CreateBuilder(args);
	ConfigurationManager configuration = builder.Configuration;
	configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);


	builder.Services.Configure<TimeSlotSettings>(builder.Configuration.GetSection("TimeSlotSettings"));

	builder.Services.AddEndpointsApiExplorer();
	builder.Services.AddScoped<DbConnectionFactory>();
	builder.Services.AddScoped<AppointmentRepository>();
	builder.Services.AddScoped<BranchRepository>();

	builder.Services.AddSwaggerGen(options =>
	{
		options.SwaggerDoc("v1", new OpenApiInfo
		{
			Version = configuration["AppSettings:ApiInfo:Version"],
			Title = configuration["AppSettings:ApiInfo:Title"],
			Description = configuration["AppSettings:ApiInfo:Description"],
			Contact = new OpenApiContact
			{
				Name = "Lindiswa Mpako",
				Email = "lindiswam@gmail.com"
			}
		});
		options.EnableAnnotations();
	});

	builder.Services.AddControllers();

	builder.Services.AddApiVersioning(options =>
	{
		options.AssumeDefaultVersionWhenUnspecified = true;
		options.DefaultApiVersion = new ApiVersion(1, 0); //same as ApiVersion.Default
		options.ReportApiVersions = true;
		options.ApiVersionReader = ApiVersionReader.Combine(
			new UrlSegmentApiVersionReader(),
			new QueryStringApiVersionReader("api-version"),
			new HeaderApiVersionReader("X-Version"),
			new MediaTypeApiVersionReader("X-Version"));
	})
	   .AddMvc(options => { })
	   .AddApiExplorer(options =>
	   {
		   options.GroupNameFormat = "'v'VVV";
		   options.SubstituteApiVersionInUrl = true;
	   });



	var app = builder.Build();

	app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

	if (app.Environment.IsDevelopment())
	{

		app.UseSwagger(c =>
		{
			c.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi2_0;
		});

		app.UseSwaggerUI(c =>
		{
			c.SwaggerEndpoint("/swagger/v1/swagger.json", "Appointment Booking System V1");
		});
	}

	app.UseHttpsRedirection();
	app.MapControllers();
	// Configure the HTTP request pipeline.
	//if (app.Environment.IsDevelopment())
	//{
	//	app.UseSwagger();
	//	app.UseSwaggerUI();
	//}

	//app.UseHttpsRedirection();

	app.Run();
}
catch (Exception ex)
{
	//log the exception

	throw;
}
finally
{
	// Ensure to flush and stop internal timers/threads before application-exit (Avoid segmentation fault on Linux)

}
