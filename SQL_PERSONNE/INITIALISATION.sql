CREATE USER USER_BDD with password = 'YOUR_PASSWORD';

EXEC sp_addrolemember 'db_datareader', 'USER_BDD';
EXEC sp_addrolemember 'db_datawriter', 'USER_BDD';