using TheSizzlingHotProducts;
using TheSizzlingHotProducts.IO;
using TheSizzlingHotProducts.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

Console.WriteLine("The Sizzling Hot Products!!!");

builder.Services.AddSingleton<IDataLoader, JsonDataLoader>()
	.AddSingleton<ISalesCalculationService, SalesCalculationService>()
	.AddSingleton<ITopProductService, TopProductService>()
	.AddSingleton<AppRunner>();

var app = builder.Build();

var appRunner = app.Services.GetRequiredService<AppRunner>();

appRunner.Run(args);