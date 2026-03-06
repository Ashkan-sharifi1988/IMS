# API Gateway Dockerfile

# Use the .NET SDK as the build environment
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files and restore dependencies
COPY ApiGateway.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app

# Use the ASP.NET runtime as the base image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "ApiGateway.dll"]

# Expose the API Gateway port
EXPOSE 80




