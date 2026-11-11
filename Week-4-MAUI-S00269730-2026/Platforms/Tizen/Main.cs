using System;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace Week_4_MAUI_S00269730_2026;

class Program : MauiApplication
{
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

	static void Main(string[] args)
	{
		var app = new Program();
		app.Run(args);
	}
}
