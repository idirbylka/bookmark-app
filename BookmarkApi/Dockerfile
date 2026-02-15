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

#Create non-root user
RUN adduser --disabled-password --home /app appuser

# Copy published app from build stage
COPY --from=build /app/publish .

# Fix permissions
RUN chown -R appuser:appuser /app

# Expose API port
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

USER root
RUN apt-get update && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
    
USER appuser
# Start API
ENTRYPOINT ["dotnet", "BookmarkApi.dll"]
