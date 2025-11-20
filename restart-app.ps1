# Скрипт для перезапуску API з оновленим кодом

Write-Host "Зупинка запущених процесів WebAPI..." -ForegroundColor Yellow

# Знайти і зупинити всі процеси dotnet що використовують порт 5000
$jobs = Get-Job | Where-Object { $_.Name -like "*dotnet*" -or $_.Command -like "*WebAPI*" }
if ($jobs) {
    $jobs | Stop-Job
    $jobs | Remove-Job
    Write-Host "Job процеси зупинено" -ForegroundColor Green
}

# Зупинити процеси які використовують порт 5000
$processes = Get-NetTCPConnection -LocalPort 5000 -ErrorAction SilentlyContinue | Select-Object -ExpandProperty OwningProcess -Unique
if ($processes) {
    foreach ($processId in $processes) {
        try {
            Stop-Process -Id $processId -Force
            Write-Host "Зупинено процес з PID: $processId" -ForegroundColor Green
        }
        catch {
            Write-Host "Не вдалося зупинити процес $processId" -ForegroundColor Red
        }
    }
}

Write-Host "`nОчікування 2 секунди..." -ForegroundColor Cyan
Start-Sleep -Seconds 2

Write-Host "`nКомпіляція проекту..." -ForegroundColor Yellow
dotnet build
if ($LASTEXITCODE -ne 0) {
    Write-Host "Помилка компіляції!" -ForegroundColor Red
    exit 1
}

Write-Host "`nЗапуск API..." -ForegroundColor Green
Set-Location "src\WebAPI"

# Запуск в фоновому режимі
$job = Start-Job -ScriptBlock {
    Set-Location "C:\Users\PeCarnya\Desktop\architec\src\WebAPI"
    dotnet run
}

Set-Location "..\..\"

Write-Host "Очікування запуску API (5 секунд)..." -ForegroundColor Cyan
Start-Sleep -Seconds 5

# Перевірка доступності
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5000/api/books" -UseBasicParsing -TimeoutSec 5
    Write-Host "`n✓ API успішно запущено на http://localhost:5000" -ForegroundColor Green
    Write-Host "✓ Swagger: http://localhost:5000/swagger" -ForegroundColor Green
    Write-Host "`nНатисніть Ctrl+C для зупинки або запустіть тести в іншому терміналі" -ForegroundColor Yellow
}
catch {
    Write-Host "`n✗ API не відповідає. Перевірте логи." -ForegroundColor Red
}

# Очікування
Write-Host "`nНатисніть будь-яку клавішу для зупинки API..." -ForegroundColor Cyan
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

# Зупинка
Stop-Job -Job $job
Remove-Job -Job $job
Write-Host "`nAPI зупинено" -ForegroundColor Yellow
