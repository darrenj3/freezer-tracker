FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore FreezerTracker/FreezerTracker.csproj
RUN dotnet publish FreezerTracker/FreezerTracker.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://0.0.0.0:5080
ENV ConnectionStrings__FreezerDb=/data/freezer.db
EXPOSE 5080
ENTRYPOINT ["dotnet", "FreezerTracker.dll"]