# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project file and restore dependencies
COPY *.csproj ./
RUN dotnet restore

# Copy source and publish
COPY . ./
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Expose API port
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# Copy published app from build stage
COPY --from=build /app/publish .

# Start API
ENTRYPOINT ["dotnet", "BookmarkApi.dll"]
