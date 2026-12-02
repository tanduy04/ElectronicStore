# Build context: repository root.
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /repo

# Restore first so the package layer is cached until a project file changes.
COPY Directory.Build.props ./
COPY src/ElectronicStore.Domain/ElectronicStore.Domain.csproj src/ElectronicStore.Domain/
COPY src/ElectronicStore.Application/ElectronicStore.Application.csproj src/ElectronicStore.Application/
COPY src/ElectronicStore.Infrastructure/ElectronicStore.Infrastructure.csproj src/ElectronicStore.Infrastructure/
COPY src/ElectronicStore.Api/ElectronicStore.Api.csproj src/ElectronicStore.Api/
RUN dotnet restore src/ElectronicStore.Api/ElectronicStore.Api.csproj

COPY src/ src/
RUN dotnet publish src/ElectronicStore.Api/ElectronicStore.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# The app still stores local Vietnam time (DateTime.Now).
ENV TZ=Asia/Ho_Chi_Minh
RUN ln -snf /usr/share/zoneinfo/$TZ /etc/localtime && echo $TZ > /etc/timezone

EXPOSE 8080
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "ElectronicStore.Api.dll"]
