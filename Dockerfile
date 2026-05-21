FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY TravelBooking_API.sln ./
COPY TravelBooking.API/TravelBooking.API.csproj TravelBooking.API/
COPY TravelBooking.Core/TravelBooking.Core.csproj TravelBooking.Core/
COPY TravelBooking.Data/TravelBooking.Data.csproj TravelBooking.Data/
COPY TravelBooking.Model/TravelBooking.Model.csproj TravelBooking.Model/
COPY TravelBooking.Repository/TravelBooking.Repository.csproj TravelBooking.Repository/
COPY TravelBooking.Service/TravelBooking.Service.csproj TravelBooking.Service/
RUN dotnet restore TravelBooking_API.sln

COPY . .
RUN dotnet publish TravelBooking.API/TravelBooking.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000
ENTRYPOINT ["dotnet", "TravelBooking.API.dll"]
