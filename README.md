# ApathyLink: a self-hosted messenger

###### This is an open-source pet project. The license section is at the bottom of this document.

This app is supposed to become a client-server for everyone to be able to self-host and enjoy.  
If not abandoned, it would allow you to text, call, stream, etc. -- and all this is hosted on your personal computer or a dedicated server.  

## How to build and use (currently in development)
### 0. Have the Visual Studio 2026, .NET 11.0 SDK and Docker Desktop installed  
### 1. Clone the repo
In git bash (or any CLI that works with git): `git clone https://github.com/evertilted/apathylink.git`  

### 2. Open the solution and build it
Solution file is located in the repo root: `/Backend/ApathyLink.slnx`.

### 3. Configure environment variables and run the docker-compose.yml 
Everything related to database deployment is located in the `/Database/` directory.  
Next to the `docker-compose.yml` file create a new file called `.env`.  
Its content must be:  
```
POSTGRES_USER=your_database_user_login
POSTGRES_PASSWORD=your_database_user_password
POSTGRES_DB=your_database_own_name
```

Specify your desired credentials and save the file.  
**Remember these credentials: you will have to set up the user secrets for Entity Framework to use.**  
<br/>
In the command shell, go to this directory and run:  
```
docker compose up
```
(or `docker-compose up` for older versions of docker desktop). After that, you will have 2 containers: the database itself and the migrator.  
<br/>
This repository provides you with the latest migrations script (/Database/Migrations/migrations.sql) that the migrator container runs to build the database schema.  
The script is idempotent so there is no risk in running both containers every time, but if you desire you can just run the `db` one once the schema is set up.

### 4. Set up the user secrets for Entity Framework
The connection string is located in the `appsettings.json` file `(/Backend/Server/appsettings.json)` and it includes no sensitive data.  
You have to provide the database credentials either via the environment variables or the `user-secrets` tool.  
<br/>
To set up your credentials, go to the WebAPI project in the CLI `(/Backend/Server/)` and run:
```
dotnet user-secrets set "db:user" "your_username"
dotnet user-secrets set "db:password" "your_user_password"
dotnet user-secrets set "db:name" "your_database_name"
```
**Remember that these credentials must exactly match the .env file you have written earlier.**    

### 5. Run both the database container and the WebAPI
Once the database is up and running and its schema is set up, you can run the server app and use it.

## API testing
This repo includes a Bruno profile with ready-to-use requests to the API.  
You may find it in the `/Backend/Bruno/` directory.

## Editing the database schema
If you want to modify the EF models, then you probably want to apply your changes to the database as well.  
<br/>
To save your changes to the migration history, run:  
```
dotnet ef migrations add <migration name> --project ../Modules/ApathyLink.Modules.DataAccess/ApathyLink.Modules.DataAccess.csproj
```

To generate the SQL script, go to the WebAPI directory and run:  
```
dotnet ef migrations script --idempotent --output ../../Database/Migrations/migrations.sql --project ../Modules/ApathyLink.Modules.DataAccess/
```
You will have the `migrations.sql` file in the `--output` directory. The provided command points right at the `database` directory.  
You will have to run the migrator container to apply your changes to the database.

## License
This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.