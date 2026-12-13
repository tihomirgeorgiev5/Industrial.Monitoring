# Stage 1: build
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
# TODO: copy the .csproj file first and run `dotnet restore` (this caches the packages)
COPY *.csproj ./
RUN dotnet restore
# TODO: copy the rest of the files and run `dotnet publish -c Release -o /app`
COPY . .
RUN dotnet publish -c Release -o /app

# Stage 2: run
FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
# TODO: copy the published output from the "build" stage into /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Industrial.Monitoring.Api.dll"]

