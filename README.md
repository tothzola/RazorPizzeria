# RazorPizzeria

A small pizza shop built with ASP.NET Core Razor Pages. I made it to follow an ASP.NET Core 6 course on Udemy.

You can pick a pizza or build your own, see the price, and place an order. Orders are saved in a database. There is no login and no payment, so use it for learning only.

## Run it

You need the .NET 6 SDK and SQL Server. The connection string in `RazorPizzeria/appsettings.json` uses SQL Server LocalDB, which runs on Windows only. On a Mac or Linux, point it to another SQL Server.

Install the database tool once, then create the database:

```bash
dotnet tool install --global dotnet-ef --version 7.0.11
```

```bash
dotnet ef database update --project RazorPizzeria
```

Start the site:

```bash
dotnet run --project RazorPizzeria --launch-profile RazorPizzeria
```

Open https://localhost:7234.

Microsoft no longer updates .NET 6. Move to a supported version before you use this for anything real.

## Structure

- `Pages/`: the pages, such as the menu, the custom pizza form and the checkout
- `Models/`: pizzas and orders
- `Data/` and `Migrations/`: the database
- `wwwroot/`: styles, images and scripts
