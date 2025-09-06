# Multi-stage Dockerfile for ACY.Carter (root)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["ACY.Carter/ACY.Carter.csproj", "ACY.Carter/"]
COPY ["ACY.CarterLibrary/ACY.CarterLibrary.csproj", "ACY.CarterLibrary/"]
RUN dotnet restore "ACY.Carter/ACY.Carter.csproj"

# Copy everything and publish
COPY . .
WORKDIR /src/ACY.Carter
RUN dotnet publish "ACY.Carter.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
ENTRYPOINT ["dotnet", "ACY.Carter.dll"]
