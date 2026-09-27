# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy the csproj first so restore is cached separately from source changes
COPY ["ResAPI.csproj", "./"]
RUN dotnet restore "ResAPI.csproj"

# Copy everything else and publish
COPY . .
RUN dotnet publish "ResAPI.csproj" -c Release -o /app/publish

# Runtime stage, no SDK, smaller image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "ResAPI.dll"]
