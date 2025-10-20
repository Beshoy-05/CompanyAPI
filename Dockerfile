# Step 1: استخدم SDK علشان تبني المشروع
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# انسخ كل ملفات المشروع
COPY . ./

# استرجع الـ packages
RUN dotnet restore

# اعمل publish في وضع Release
RUN dotnet publish -c Release -o out

# Step 2: استخدم Runtime فقط لتشغيل التطبيق
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/out ./

# شغّل الـ DLL الرئيسي بتاع المشروع
ENTRYPOINT ["dotnet", "Company_Management_Web_API.dll"]
