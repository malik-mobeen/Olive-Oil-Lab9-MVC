# Olive Oil Product Management — Lab 9
Software Modeling & Technology | Mobeen Ahmad

ASP.NET Core MVC classroom project with Entity Framework Core and SQLite. Demonstrates product CRUD, validation and persistent storage. No authentication; local classroom use only.

## Run
Install .NET 8 SDK. Open the extracted folder in VS Code and run `dotnet restore` then `dotnet run`. Open the localhost URL printed in the terminal. The database is created automatically with two sample products.

## Test
Add a product, edit its price, restart the app to verify persistence, then delete the product. Try a negative stock value to verify validation.

## Structure
Models hold product data, Controllers handle requests, Views render HTML, Data handles SQLite access. The database file is generated locally; do not upload it.
