FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["clean architecture.sln", "."]
COPY ["src/CleanArchitecture.WebApi/CleanArchitecture.WebApi.csproj", "src/CleanArchitecture.WebApi/"]
COPY ["src/Core/CleanArchitecture.Application/CleanArchitecture.Application.csproj", "src/Core/CleanArchitecture.Application/"]
COPY ["src/Core/CleanArchitecture.Domain/CleanArchitecture.Domain.csproj", "src/Core/CleanArchitecture.Domain/"]
COPY ["src/External/CleanArchitecture.Infrastructure/CleanArchitecture.Infrastructure.csproj", "src/External/CleanArchitecture.Infrastructure/"]
COPY ["src/External/CleanArchitecture.Persistence/CleanArchitecture.Persistence.csproj", "src/External/CleanArchitecture.Persistence/"]
COPY ["src/External/CleanArchitecture.Presentation/CleanArchitecture.Presentation.csproj", "src/External/CleanArchitecture.Presentation/"]
RUN dotnet restore "src/CleanArchitecture.WebApi/CleanArchitecture.WebApi.csproj"

COPY . .
WORKDIR /src/src/CleanArchitecture.WebApi
RUN dotnet publish "CleanArchitecture.WebApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CleanArchitecture.WebApi.dll"]
