FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["FeedbackSpark.API/FeedbackSpark.API.csproj", "FeedbackSpark.API/"]
COPY ["FeedbackSpark.Core/FeedbackSpark.Core.csproj", "FeedbackSpark.Core/"]
COPY ["FeedbackSpark.Data/FeedbackSpark.Data.csproj", "FeedbackSpark.Data/"]
RUN dotnet restore "FeedbackSpark.API/FeedbackSpark.API.csproj"
COPY . .
WORKDIR "/src/FeedbackSpark.API"
RUN dotnet build "FeedbackSpark.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FeedbackSpark.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FeedbackSpark.API.dll"]
