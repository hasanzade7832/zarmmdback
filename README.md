# ASP.NET Core API with SignalR for Gold Trading

## Introduction

This repository hosts the source code for an ASP.NET Core API, which includes a SignalR implementation designed for real-time communication in a gold trading application. The API handles stock trading operations and provides robust real-time data updates, ensuring seamless and timely information delivery to all connected clients.

## Development

To start developing locally, follow these steps:

### Prerequisites 

Ensure that you have .NET Core SDK and SQL Server installed on your machine. 

### Environment Variables 

Add the following environment variables to your PC's system environment variables:

- **Development**:  
  `STOCK_TRADING_DB_CONNECTION="Server=<YOUR_SERVER>;Database=GTC;Trusted_Connection=True;Integrated Security=True;TrustServerCertificate=True"`

### Database Migrations

To set up and update the database schema, use the following Entity Framework Core commands. These commands allow you to add and update migrations as the database structure changes.

1. **Add Migration**  
   Run this command to add a new migration:
   ```bash
   Add-Migration MIGRATIONNAME -Project DataAccess -StartupProject GoldTradingCore
   ```

2. **Update Database**  
   Use this command to apply the latest migration to your database:
   ```bash
   Update-Database
   ```

## Deployment to IIS

To deploy the application to IIS, follow these steps:

### Step 1: Publish the Application

1. Open a terminal in your project directory.
2. Run the following command to publish the application:
   ```bash
   dotnet publish -c Release -o ./publish
   ```

### Step 2: Set Up IIS

1. **Install the .NET Core Hosting Bundle**  
   Download and install the latest .NET Core Hosting Bundle from the [.NET Core Downloads page](https://dotnet.microsoft.com/download/dotnet). This bundle includes everything necessary to host your ASP.NET Core application in IIS.

2. **Configure IIS**  
   Open **Internet Information Services (IIS) Manager** and follow these steps:

   - In IIS, right-click on **Sites** and select **Add Website**.
   - Set the **Site name** and specify the **Physical path** to the `publish` folder created in Step 1.
   - Configure the **Binding** settings (usually port 80 for HTTP or 443 for HTTPS).
   - Click **OK** to add the site.

3. **Install the WebSocket Protocol**

   SignalR requires WebSocket support. To enable WebSocket support in IIS, follow these steps:

   - Open **Server Manager**.
   - Click on **Manage** > **Add Roles and Features**.
   - Go through the **Add Roles and Features Wizard**:
     - Select **Role-based or feature-based installation**.
     - Choose your server from the server pool.
     - Expand **Web Server (IIS)** > **Web Server** > **Application Development**.
     - Check **WebSocket Protocol**.
   - Complete the installation and close the wizard.

   **Restart IIS (Optional)**  
   After installation, open a Command Prompt with Administrator privileges and run:
   ```bash
   iisreset
   ```

### Step 3: Configure Environment Variables

On the server, add the following environment variables for production:

- **Production Connection String**:  
  ```plaintext
  STOCK_TRADING_DB_CONNECTION="Server=<YourServer>;Database=GTC;User ID=<YourUser>;Password=<YourUserPassword>;MultipleActiveResultSets=true;TrustServerCertificate=True"
  ```

### Step 4: Start the Application

1. Open a browser and navigate to the URL configured for your IIS website.
2. Verify the application is running and that real-time features are functioning as expected.

## Environment Variables

The application requires the following environment variables:

- **Development Connection String**:  
  ```plaintext
  STOCK_TRADING_DB_CONNECTION="Server=<YOUR_SERVER>;Database=GTC;Trusted_Connection=True;Integrated Security=True;TrustServerCertificate=True"
  ```

- **Production Connection String**:  
  ```plaintext
  STOCK_TRADING_DB_CONNECTION="Server=<YourServer>;Database=GTC;User ID=<YourUser>;Password=<YourUserPassword>;MultipleActiveResultSets=true;TrustServerCertificate=True"
  ```
