# 🚀 ChatBoti8a – Guía de Despliegue y Migraciones

## 📦 Despliegue con Docker Swarm

### 1. Inicializar Swarm en tu repositorio

```bash
cd <~/turepo>
sudo docker swarm init
```

---

### 2. Configurar Secrets

```bash
echo "******************" | sudo docker secret create SECRET_FOR_KEY -
echo "******************" | sudo docker secret create TWILIO_AUTH_TOKEN -
echo "******************" | sudo docker secret create TWILIO_ACCOUNT_SID -
echo "******************" | sudo docker secret create TWILIO_FROM_NUMBER -
echo "server=db;port=3306;database=chatboti8a;user=root;password=*******************" | sudo docker secret create CHATBOT_CONNECTION_STRING -
echo "******************" | sudo docker secret create OPENAI_ENDPOINT -
echo "******************" | sudo docker secret create OPENAI_KEY -
echo "text-3-large"      | sudo docker secret create OPENAI_EMBEDDING_DEPLOYMENT -
echo "gpt-35-turbo"      | sudo docker secret create OPENAI_GPT_DEPLOYMENT -
echo "qdrant:6334"       | sudo docker secret create QDRANT_URL -
echo "**************************"       | sudo docker secret create GOOGLE_REDIRECT_URI -
echo "**************************"       | sudo docker secret create GOOGLE_CLIENT_SECRET -
echo "**************************"       | sudo docker secret create GOOGLE_CLIENT_ID -
echo "**************************"       | sudo docker secret create SENDGRID_API_KEY -
sudo docker secret create google_credentials /home/usuario/i8asolutions-4c5943703d31.json
```

Eliminar un secret:

```bash
sudo docker secret rm <SECRET_NAME>
```

---

### 3. Build de la imagen

```bash
sudo docker build -t chatbot_api:latest .
```

---

### 4. Deploy del stack

```bash
sudo docker stack deploy -c docker-compose.yml chatboti8a
```

Eliminar stack:

```bash
sudo docker stack rm chatboti8a
```

---

### 5. Verificar la API

```bash
curl http://localhost:8080/api/SuperAdmin
```

---

### 6. Comandos útiles

- Ver servicios del stack:

```bash
sudo docker stack services chatboti8a
```

- Ver logs de un contenedor:

```bash
sudo docker logs -f <nombre_contenedor>
```

---

## 🗄️ Migración de Base de Datos MySQL
### Preparación
En local hacemos la migracion con EF
	
	```bash
		dotnet build
		dotnet ef migrations add <nombredelamigracion>>
		dotnet ef database update
		dotnet ef migrations list
		# Seleccionamos la migracion de origen y destino
		# Migracion origen: Ultima migracion aplicada en produccion
		# Migracion destino: Ultima migracion creada en local
		# dotnet ef migrations script <migracion de origen> <migracion de destino> -o migration.sql

	```

### 1. Verificar contenedor de MySQL

```bash
sudo docker ps
```

Ejemplo:

```
CONTAINER ID   IMAGE       COMMAND                  NAMES
a1b2c3d4e5f6   mysql:8     "docker-entrypoint.s…"   chatboti8a-db
```

---

### 2. Backup de la base de datos

```bash
docker exec -it <nombre_contenedor_mysql>     mysqldump -u root -p chatboti8a > backup.sql
```

---

### 3. Ejecutar la migración

```bash
docker cp migrations.sql <nombre_contenedor_mysql>:/tmp/migrations.sql
docker exec -it <nombre_contenedor_mysql> bash
mysql -u root -p chatboti8a < /tmp/migrations.sql
```

---

### 4. Verificar migración

Ingresar a MySQL:

```bash
docker exec -it <nombre_contenedor_mysql> mysql -u root -p chatboti8a
```

Y dentro de MySQL:

```sql
SHOW TABLES;
```

---

### 5. Notas finales

- Siempre hacer **backup** antes de aplicar cambios en producción.  
- Para migraciones futuras, reemplazar `migrations.sql` por el nuevo script.  

