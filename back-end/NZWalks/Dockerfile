# Sử dụng .NET SDK 6.0 để build
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /app

# Copy solution file và project file
COPY *.sln ./
COPY NZWalks.API/*.csproj ./NZWalks.API/

# Restore dependencies
RUN dotnet restore

# Copy toàn bộ source code
COPY . .

# Build project
WORKDIR /app/NZWalks.API
RUN dotnet publish -c Release -o /app/publish

# Tạo runtime image
FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app

# Cài đặt netcat
RUN apt-get update && apt-get install -y netcat && rm -rf /var/lib/apt/lists/*

# Copy file đã publish từ build stage
COPY --from=build /app/publish .

# Expose port
EXPOSE 80

# Chạy ứng dụng
ENTRYPOINT ["dotnet", "NZWalks.API.dll"]