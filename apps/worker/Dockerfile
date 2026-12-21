FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/MedSlot.Worker/MedSlot.Worker.csproj src/MedSlot.Worker/
COPY src/MedSlot.Appointments/MedSlot.Appointments.csproj src/MedSlot.Appointments/
COPY src/MedSlot.Appointments.Contracts/MedSlot.Appointments.Contracts.csproj src/MedSlot.Appointments.Contracts/
COPY src/MedSlot.Telegram/MedSlot.Telegram.csproj src/MedSlot.Telegram/
RUN dotnet restore src/MedSlot.Worker

COPY .editorconfig ./
COPY src/ src/
RUN dotnet publish src/MedSlot.Worker --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/runtime:11.0
WORKDIR /app
COPY --from=build /app .

USER $APP_UID
ENTRYPOINT ["dotnet", "MedSlot.Worker.dll"]
