@ECHO OFF
if not exist vars-postgres.env copy vars-postgres.env.example vars-postgres.env
if not exist vars-spring.env copy vars-spring.env.example vars-spring.env
docker compose up --build -d
docker compose ps
pause
