# Azure deployment

PUCITians can run on Azure App Service. The app still uses SQLite, so the database file must live on a writable path.

## Local publish

```
cd PUCITians_WEB
dotnet publish -c Release -o C:\Publish\PUCITians-Azure
```

## App Service settings

1. Create a Windows or Linux App Service on the .NET 10 runtime.
2. Set this application setting, which overrides `ConnectionStrings:DefaultConnection`:

```
ConnectionStrings__DefaultConnection=Data Source=D:\home\data\pucitians.db;Cache=Shared
```

On Linux use:

```
ConnectionStrings__DefaultConnection=Data Source=/home/data/pucitians.db;Cache=Shared
```

3. Deploy the publish folder, or from the project folder:

```
az webapp deploy --resource-group <group> --name <app-name> --src-path C:\Publish\PUCITians-Azure --type zip
```

`Program.cs` creates the SQLite directory on startup and applies migrations.

SQLite on App Service is enough for a course demo. The file stays on the instance disk, so a scale-out or slot swap can start from an empty database and seed again.

## Azure CLI on this machine

Azure CLI was not installed when this note was written. Install it, run `az login`, then create the resource group and web app before the deploy command above.
