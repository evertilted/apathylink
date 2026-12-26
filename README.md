# ApathyLink: a self-hosted messenger

###### This is an open-source pet project. The license section is at the bottom of this document.

This app is supposed to become a client-server for everyone to be able to self-host and enjoy.  
If not abandoned, it would allow you to text, call, stream, etc. -- and all this is hosted on your personal computer or a dedicated server.  

## How to build and use (currently in development)
### Prerequisites. Have the Visual Studio 2026, .NET 11.0 SDK and Docker Desktop v2 installed  
### 1. Clone the repo
In git bash (or any CLI that works with git):
```
git clone https://github.com/evertilted/apathylink.git
```

### 2. Open the solution and build it
The backend solution file is located at `/Backend/ApathyLink.slnx`.

### 3. Configure environment variables and secrets
To run this app you will need to first configure all credentials and secrets.  
<br/>
Go to `/Database/` and there create a file named `.env`.  
Its content must be:  
```
BACKEND_DB_USER=backend_db_admin_login
BACKEND_DB_PASSWORD=backend_db_admin_password
BACKEND_DB=backend_db_name_any_word_works
BACKEND_DB_OUTER_PORT=any_unoccupied_port_but_usually_5432

KC_DB_USER=keycloak_db_admin_login
KC_DB_PASSWORD=keycloak_db_admin_password
KC_DB=keycloak_db_name_any_word_works
KC_DB_OUTER_PORT=any_unoccupied_port_but_usually_5432

KC_BOOTSTRAP_ADMIN_USERNAME=keycloak_admin_login
KC_BOOTSTRAP_ADMIN_PASSWORD=keycloak_admin_password
KC_OUTER_PORT=any_unoccupied_port_but_usually_8080
KC_CLIENT_SECRET=keycloak_client_secret_code_any_string_without_spaces_works
```

#### PORTS MUST NOT INTERSECT AND MUST ALL BE UNOCCUPIED WITH ANY OTHER PROCESSES.  
These are the environment variables (with secrets such as logins and passwords) for the docker containers. For running the backend, you will also have to set up user secrets using `dotnet user-secrets` tool.  
<br/>
Open a command shell, `cd` to the `/Backend/Server/` directory and run these commands:
```
dotnet user-secrets init
dotnet user-secrets set "db:user" "backend_db_admin_login"
dotnet user-secrets set "db:password" "backend_db_admin_password"
dotnet user-secrets set "db:name" "backend_db_name"
```
**Please note that these credentials must exactly match those you provided in the `.env` file.**  
<br/>
The variables secrets are now set up; if you wish to test the backend API with the provided Bruno profile (`/Backend/Bruno/`) you will also have to provide your KC_CLIENT_SECRET value in the environment settings, 'secrets' tab, in the Bruno app.

### 4. Run docker-compose.yml
In the command shell, `cd` to `/Database/` and run:
```
docker compose up -d
```
After some time, all containers should be up and configured, ready to use.

### 5. Run the web API
You can now run the solution you've build at step 2.  
If everything was done according to this instruction, the server should be up and running.

## API testing
This repo includes a Bruno profile with ready-to-use requests to the API, you may find it in the `/Backend/Bruno/` directory.  
<br/>
Remember to set up the `KC_CLIENT_SECRET` to be able to get access token from Keycloak: the collection is configured for auto-fetching the access token on requests. You will be prompted to sign up or sign in existing account (there are none as you have just deployed everything and there is no user data yet).

## About the backend database
The backend database is run in the 'backend-database' container and it has no init script. It does however get initialized with a schema, when the 'backend-database-migrator' runs after 'backend-database' is marked 'Healthy', meaning it is ready for work.  
<br/>
This repo provides you with the latest backend database schema in the form of an SQL script located at `/Database/backend-migrations/migrations.sql`. This script is idempotent and you don't have to worry about it overwriting or corrupting your data when the migrator container starts.

If you want to modify EF models, then you probably want to apply your changes to the database as well.  
<br/>
To save your changes to the migration history, run:  
```
dotnet ef migrations add <migration name> --project ../Modules/ApathyLink.Modules.DataAccess/ApathyLink.Modules.DataAccess.csproj
```

To generate and idempotent SQL migration script, `cd` to `/Backend/Server/` directory and run:  
```
dotnet ef migrations script --idempotent --output ../../Database/backend-migrations/migrations.sql --project ../Modules/ApathyLink.Modules.DataAccess/
```
You will have the `migrations.sql` file in the `--output` directory (the command provided in this instruction puts it to /Database/backend-migrations/ -- to the right place).  
<br/>
You will have to run the migrator container to apply your changes to the database either from Docker Desktop app or using the command:
```
docker compose up backend-database-migrator -d
```

Also be aware that the data is actually stored in the `Database/pgdata/*` directory (it will be created after you run docker-compose.yml for the first time), meaning you can recreate docker containers without losing your data.
### Configuring Keycloak
docker-compose.yml is written in such way it deploys a container with Keycloak and imports a basic preconfigured realm '`apathy-web`' from a .json file located at `/Database/keycloak-settings/realms/`.  
<br/>
It also applies a custom user profile configuration that makes the first and last names unnecessary on registration. This profile is located at `/Database/keycloak-settings/user-profiles/` and is imported in a separate container called 'keycloak-configurator' that only runs after Keycloak itself is marked 'Healthy'.

## License
This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.