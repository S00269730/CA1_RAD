using System;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace Week3MauiS00269730;

class Program : MauiApplication
{
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

	static void Main(string[] args)
	{
		var app = new Program();
		app.Run(args);
	}
}
