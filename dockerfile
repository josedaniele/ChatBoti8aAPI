# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app
COPY . ./

RUN dotnet restore "ChatBoti8aAPI.sln"
RUN dotnet publish "ChatBoti8aAPI.csproj" -c Release -o out
# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/out ./
EXPOSE 5000
EXPOSE 5001

ENTRYPOINT ["dotnet", "ChatBoti8aAPI.dll"]
