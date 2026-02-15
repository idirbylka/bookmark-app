# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

COPY *.csproj ./
RUN dotnet restore

COPY . ./
RUN dotnet publish -c Release -o dist

# Runtime stage (non-root nginx)
FROM nginxinc/nginx-unprivileged:alpine AS final
WORKDIR /usr/share/nginx/html

# root only for install + cleanup + copying + config edits
USER 0
RUN apk add --no-cache gettext
RUN rm -rf ./*

COPY --from=build /app/dist/wwwroot .
COPY nginx.conf /etc/nginx/conf.d/default.conf


RUN chown -R 101:0 /usr/share/nginx/html
# drop back to non-root (this image uses uid 101)
USER 101

EXPOSE 8081
CMD ["sh", "-c", "envsubst < /usr/share/nginx/html/appsettings.json.template > /usr/share/nginx/html/appsettings.json && exec nginx -g 'daemon off;'"]
