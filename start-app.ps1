Write-Host "Запуск додатку..." -ForegroundColor Green

# Запуск додатку в фоновому режимі
$job = Start-Job -ScriptBlock {
    Set-Location "C:\Users\PeCarnya\Desktop\architec\src\WebAPI"
    dotnet run
}

Write-Host "Очікування запуску сервера..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

# Відкрити браузер
Write-Host "Відкриття браузера..." -ForegroundColor Green
Start-Process "http://localhost:5000/swagger"

Write-Host "`nДодаток запущено! Натисніть будь-яку клавішу для зупинки..." -ForegroundColor Cyan
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

# Зупинити додаток
Stop-Job $job
Remove-Job $job
Write-Host "Додаток зупинено." -ForegroundColor Red
