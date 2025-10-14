# FoodDelivery

A .NET-based food delivery application built with ASP.NET Core and Entity Framework.

## Setup

### Configuration Files

Before running the application, you need to create your local configuration files:

1. Copy `API/appsettings.Template.json` to `API/appsettings.json`
2. Copy `API/appsettings.Development.Template.json` to `API/appsettings.Development.json`
3. Update the connection strings and other sensitive configuration values in these files

### Database

Make sure to update the connection string in your appsettings files to match your local database setup.

## Project Structure

- **API**: Web API project containing controllers and API configuration
- **Core**: Domain entities and business logic
- **Infrastructure**: Data access layer with Entity Framework configuration
