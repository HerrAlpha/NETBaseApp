# Document Setup and Usage

# Installing

## 1\. Set Up Database

Edit in appsettings.json at DefaultConnection part:

```plain
"DefaultConnection": "server=localhost;port=3306;database=mindra;user=root;password=;"

// CHANGE database, user, and password
```

## 2\. Restore Package

```plain
dotnet restore
```

## 3\. Installing EF Tools

```haskell
dotnet tool install --global dotnet-ef
dotnet ef --version
```

## 4\. Create Model

Create model to make table in database

*   Generate Model

```plain
dotnet run -- create:model YOUR_MODEL_NAME
```

*   Edit Model
*   Migrate to database

```plain
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 5\. Create Controller

*   Generate Controller

```plain
dotnet run -- create:controller YOUR_CONTROLLER_NAME
```

*   Edit Controller

## 6\. Rollback Database

When new table is available, use this command

```powershell
dotnet-ef database drop --force
dotnet-ef migrations remove
dotnet-ef migrations add InitialCreate
dotnet-ef database update
```

For Linux Version

```bash
dotnet dotnet-ef database drop --force
dotnet dotnet-ef migrations remove
dotnet dotnet-ef migrations add InitialCreate
dotnet dotnet-ef database update
```


## 7\. Preparing system app (only once)

```bash
sudo nano /etc/systemd/system/mindra.service
```

```bash
[Unit]
Description=My .NET Core Application

[Service]
WorkingDirectory=/var/www/mindra-api
ExecStart=/usr/bin/dotnet /var/www/mindra-api/mindra.dll
Restart=always
# Restart service after 10 seconds if the dotnet service crashes:
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=dotnet-example
User=root
Environment=ASPNETCORE_ENVIRONMENT=Development

[Install]
WantedBy=multi-user.target

```


## 8\. Reset App in VPS

*   Publish as executable app

```bash
dotnet publish -c Release -o /var/www/mindra-api
```

*   Stop System First!!!
```bash
sudo systemctl stop mindra
```

*   Reset activity

```bash
dotnet build
dotnet publish -c Release -o /var/www/mindra-api --runtime linux-x64
sudo systemctl daemon-reload
sudo systemctl restart mindra
sudo systemctl status mindra


```

# PROCEDURE DEVELOPMENT

## 1. IDE
Install software for Development
*   Microsoft Visual Studio (for .NET SDK)
*   Jetbrain Rider for development (Paid or Educational Packages)

## 2. AFTER PULL / CLONE
After pull or clone, there's a procedure you should do.
*   Clean .NET project to cleaning caches
```bash
dotnet clean
```
*   Restore .NET for recovery or reinstall dependency according to project solution
```bash
dotnet restore
```

##  3. BEFORE PUSH
Before you push, there's some procedure you must follow.
*   Make sure you must to pull from main then merge into your branches
*   Clean .NET Project
```bash
dotnet clean
```
*   Build .NET to check there was any errors
```bash
dotnet build
```
*   Push only .cs file, not debug, build, and appsettings.json (except there's has additional private key)

##  4. CHECK ERRORS
Before you push, you must check if there's any errors
*   Build .NET project
```bash
dotnet build
```
*   Try run .NET project to find any error if in build error is empty
```bash
dotnet run
```

# API DOCUMENTATION

```bash
https://app.clickup.com/9018918325/v/dc/8ct3hdn-1038
```
