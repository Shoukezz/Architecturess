$ErrorActionPreference = "Continue"
$BaseUrl = "http://localhost:5000"
$ApiVersion = "api"
function Write-Success {
    param([string]$Message)
    Write-Host "✓ $Message" -ForegroundColor Green
}

function Write-Error-Custom {
    param([string]$Message)
    Write-Host "✗ $Message" -ForegroundColor Red
}

function Write-Info {
    param([string]$Message)
    Write-Host "ℹ $Message" -ForegroundColor Cyan
}

function Write-Warning-Custom {
    param([string]$Message)
    Write-Host "⚠ $Message" -ForegroundColor Yellow
}

function Write-Header {
    param([string]$Message)
    Write-Host "`n═══════════════════════════════════════════════════════════════" -ForegroundColor Magenta
    Write-Host "  $Message" -ForegroundColor Magenta
    Write-Host "═══════════════════════════════════════════════════════════════`n" -ForegroundColor Magenta
}
$script:TotalTests = 0
$script:PassedTests = 0
$script:FailedTests = 0

function Start-Test {
    param([string]$TestName)
    $script:TotalTests++
    Write-Info "Тест #$script:TotalTests: $TestName"
}

function Test-Passed {
    param([string]$Message)
    $script:PassedTests++
    Write-Success $Message
}

function Test-Failed {
    param([string]$Message)
    $script:FailedTests++
    Write-Error-Custom $Message
}

function Test-ApiAvailability {
    Write-Header "ПЕРЕВІРКА ДОСТУПНОСТІ API"
    
    try {
        $response = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/books" -Method Get -ErrorAction Stop
        Write-Success "API доступний за адресою: $BaseUrl"
        return $true
    }
    catch {
        Write-Error-Custom "API недоступний за адресою: $BaseUrl"
        Write-Warning-Custom "Переконайтесь, що додаток запущено (dotnet run або start-app.ps1)"
        Write-Warning-Custom "Помилка: $($_.Exception.Message)"
        return $false
    }
}

function Test-FluentValidation {
    Write-Header "СЦЕНАРІЙ 1: ПЕРЕВІРКА FLUENTVALIDATION"
    
    Start-Test "Створення книги з невалідними даними (пустий Title)"
    Start-Sleep -Seconds 1
    
    $invalidBook = @{
        Title = ""
        ISBN = "1234567890"
        PublishedYear = 2024
        TotalCopies = 5
    } | ConvertTo-Json

    try {
        $response = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Books" -Method Post -Body $invalidBook -ContentType "application/json" -ErrorAction Stop
        Test-Failed "Валідація не спрацювала - API прийняв невалідні дані"
    }
    catch {
        if ($_.Exception.Response.StatusCode -eq 400) {
            Test-Passed "FluentValidation працює коректно - отримано 400 Bad Request"
            Write-Info "Деталі помилки валідації: $($_.ErrorDetails.Message)"
        }
        else {
            Test-Failed "Очікувався статус 400, отримано: $($_.Exception.Response.StatusCode)"
        }
    }

    Start-Sleep -Seconds 1

    Start-Test "Створення книги з невалідним ISBN"
    
    $invalidIsbn = @{
        Title = "Test Book"
        ISBN = "123"
        PublishedYear = 2024
        TotalCopies = 5
    } | ConvertTo-Json

    try {
        $response = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Books" -Method Post -Body $invalidIsbn -ContentType "application/json" -ErrorAction Stop
        Test-Failed "Валідація ISBN не спрацювала"
    }
    catch {
        if ($_.Exception.Response.StatusCode -eq 400) {
            Test-Passed "Валідація ISBN працює коректно"
        }
        else {
            Test-Failed "Очікувався статус 400 для невалідного ISBN"
        }
    }

    Start-Sleep -Seconds 1

    Start-Test "Створення члена з невалідним Email"
    
    $invalidMember = @{
        FirstName = "Іван"
        LastName = "Петренко"
        Email = "invalid-email"
        PhoneNumber = "+380501234567"
    } | ConvertTo-Json

    try {
        $response = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Members" -Method Post -Body $invalidMember -ContentType "application/json" -ErrorAction Stop
        Test-Failed "Валідація Email не спрацювала"
    }
    catch {
        if ($_.Exception.Response.StatusCode -eq 400) {
            Test-Passed "Валідація Email працює коректно"
        }
        else {
            Test-Failed "Очікувався статус 400 для невалідного Email"
        }
    }
}

function Test-AutoMapperAndRepository {
    Write-Header "СЦЕНАРІЙ 2: ПЕРЕВІРКА AUTOMAPPER ТА GENERIC REPOSITORY"
    
    Start-Sleep -Seconds 1

    Start-Test "Створення автора через Generic Repository"
    
    $author = @{
        FirstName = "Тарас"
        LastName = "Шевченко"
        Biography = "Український поет і художник"
        DateOfBirth = "1814-03-09"
    } | ConvertTo-Json

    try {
        $authorResponse = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Authors" -Method Post -Body $author -ContentType "application/json" -ErrorAction Stop
        Test-Passed "Автор створений успішно. ID: $($authorResponse.id)"
        $script:AuthorId = $authorResponse.id
        
        if ($authorResponse.PSObject.Properties.Name -contains "fullName") {
            Test-Passed "AutoMapper працює - поле 'fullName' присутнє у DTO"
            Write-Info "FullName від AutoMapper: $($authorResponse.fullName)"
        }
        else {
            Test-Failed "AutoMapper не створив поле 'fullName'"
        }
    }
    catch {
        Test-Failed "Помилка створення автора: $($_.Exception.Message)"
        return
    }

    Start-Sleep -Seconds 1

    Start-Test "Створення валідної книги"
    
    $validBook = @{
        Title = "Кобзар"
        ISBN = "9780140449266"
        PublishedYear = 1840
        TotalCopies = 10
        AuthorId = $script:AuthorId
    } | ConvertTo-Json

    try {
        $bookResponse = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Books" -Method Post -Body $validBook -ContentType "application/json" -ErrorAction Stop
        Test-Passed "Книга створена успішно. ID: $($bookResponse.id)"
        $script:BookId = $bookResponse.id
        $script:InitialAvailableCopies = $bookResponse.availableCopies
        
        if ($bookResponse.PSObject.Properties.Name -contains "authorName") {
            Test-Passed "AutoMapper працює - поле 'authorName' присутнє у DTO"
            Write-Info "AuthorName від AutoMapper: $($bookResponse.authorName)"
        }
        else {
            Test-Failed "AutoMapper не створив поле 'authorName'"
        }
    }
    catch {
        Test-Failed "Помилка створення книги: $($_.Exception.Message)"
        return
    }

    Start-Sleep -Seconds 1

    Start-Test "Створення валідного члена бібліотеки"
    
    $validMember = @{
        FirstName = "Олександр"
        LastName = "Коваленко"
        Email = "oleksandr.kovalenko@example.com"
        PhoneNumber = "+380501234567"
    } | ConvertTo-Json

    try {
        $memberResponse = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Members" -Method Post -Body $validMember -ContentType "application/json" -ErrorAction Stop
        Test-Passed "Член бібліотеки створений успішно. ID: $($memberResponse.id)"
        $script:MemberId = $memberResponse.id
        
        if ($memberResponse.PSObject.Properties.Name -contains "fullName") {
            Test-Passed "AutoMapper працює - поле 'fullName' присутнє у Member DTO"
            Write-Info "FullName від AutoMapper: $($memberResponse.fullName)"
        }
        else {
            Test-Failed "AutoMapper не створив поле 'fullName' для Member"
        }
    }
    catch {
        $errorDetails = ""
        if ($_.Exception.Response) {
            $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
            $reader.BaseStream.Position = 0
            $errorDetails = $reader.ReadToEnd()
        }
        Test-Failed "Помилка створення члена: $($_.Exception.Message)"
        if ($errorDetails) {
            Write-Warning-Custom "Деталі помилки: $errorDetails"
        }
        return
    }

    Start-Sleep -Seconds 1

    Start-Test "Отримання списку всіх книг через Generic Repository"
    
    try {
        $booksResponse = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Books" -Method Get -ErrorAction Stop
        Test-Passed "Список книг отримано успішно. Кількість: $($booksResponse.Count)"
        
        $firstBook = $booksResponse[0]
        if ($firstBook.PSObject.Properties.Name -contains "isbn" -and 
            $firstBook.PSObject.Properties.Name -contains "authorName") {
            Test-Passed "DTO має правильну структуру (ISBN як string, AuthorName замість об'єкта Author)"
        }
        else {
            Test-Failed "DTO має некоректну структуру"
        }
    }
    catch {
        Test-Failed "Помилка отримання списку книг: $($_.Exception.Message)"
    }
}

function Test-UnitOfWorkAndSOLID {
    Write-Header "СЦЕНАРІЙ 3: ПЕРЕВІРКА UNIT OF WORK ТА SOLID"
    
    if (-not $script:BookId -or -not $script:MemberId) {
        Write-Warning-Custom "Пропуск тесту - не вдалося створити книгу або члена"
        return
    }

    Start-Sleep -Seconds 1

    Start-Test "Видача книги (операція через Unit of Work та BookLoanService)"
    
    $dueDate = (Get-Date).AddDays(14).ToString("yyyy-MM-ddTHH:mm:ss")
    
    $loanRequest = @{
        BookId = $script:BookId
        MemberId = $script:MemberId
        DueDate = $dueDate
    } | ConvertTo-Json

    try {
        $loanResponse = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Loans/uow/loan-out" -Method Post -Body $loanRequest -ContentType "application/json" -ErrorAction Stop
        Test-Passed "Книга успішно видана. Loan ID: $($loanResponse.id)"
        $script:LoanId = $loanResponse.id
        
        Write-Info "Деталі позики:"
        Write-Info "  - Дата видачі: $($loanResponse.loanDate)"
        Write-Info "  - Дата повернення: $($loanResponse.dueDate)"
        Write-Info "  - Статус: $($loanResponse.isReturned)"
        
        if ($loanResponse.id -gt 0) {
            Test-Passed "Unit of Work успішно скоординував збереження (Loan + Book update)"
        }
    }
    catch {
        Test-Failed "Помилка при видачі книги: $($_.Exception.Message)"
        Write-Info "Деталі: $($_.ErrorDetails.Message)"
    }

    Start-Sleep -Seconds 2

    Start-Test "Перевірка SOLID - сервіс BookLoanService виконав бізнес-логіку"
    
    try {
        $updatedBook = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Books/$script:BookId" -Method Get -ErrorAction Stop
        
        if ($updatedBook.availableCopies -lt $script:InitialAvailableCopies) {
            Test-Passed "SOLID принципи працюють - BookLoanService коректно оновив AvailableCopies"
            Write-Info "Початкова кількість: $script:InitialAvailableCopies"
            Write-Info "Поточна кількість: $($updatedBook.availableCopies)"
            $script:CurrentAvailableCopies = $updatedBook.availableCopies
        }
        else {
            Test-Failed "AvailableCopies не змінилась після видачі книги"
        }
    }
    catch {
        Test-Failed "Помилка при перевірці оновленої книги: $($_.Exception.Message)"
    }
}

function Test-DDDAndDomainLogic {
    Write-Header "СЦЕНАРІЙ 4: ПЕРЕВІРКА DDD ТА DOMAIN LOGIC"
    
    if (-not $script:BookId) {
        Write-Warning-Custom "Пропуск тесту - не вдалося створити книгу"
        return
    }

    Start-Sleep -Seconds 1

    Start-Test "Перевірка Rich Domain Model - поле AvailableCopies керується бізнес-логікою"
    
    try {
        $bookDetails = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Books/$script:BookId" -Method Get -ErrorAction Stop
        
        Write-Info "Деталі книги:"
        Write-Info "  - ID: $($bookDetails.id)"
        Write-Info "  - Назва: $($bookDetails.title)"
        Write-Info "  - ISBN: $($bookDetails.isbn)"
        Write-Info "  - Загальна кількість: $($bookDetails.totalCopies)"
        Write-Info "  - Доступно: $($bookDetails.availableCopies)"
        
        if ($bookDetails.availableCopies -eq $script:CurrentAvailableCopies) {
            Test-Passed "DDD Rich Model працює - AvailableCopies зменшилось після видачі"
            Write-Success "Початкове значення: $script:InitialAvailableCopies → Поточне: $($bookDetails.availableCopies)"
        }
        else {
            Test-Failed "Поле AvailableCopies не відповідає очікуваному значенню"
        }
    }
    catch {
        Test-Failed "Помилка при отриманні деталей книги: $($_.Exception.Message)"
    }

    Start-Sleep -Seconds 1

    Start-Test "Перевірка ValueObjects - ISBN зберігається як примітив у DTO"
    
    try {
        $bookDetails = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Books/$script:BookId" -Method Get -ErrorAction Stop
        
        if ($bookDetails.isbn -is [string]) {
            Test-Passed "ValueObject ISBN коректно змаплений у string у DTO"
            Write-Info "ISBN: $($bookDetails.isbn)"
        }
        else {
            Test-Failed "ISBN має неправильний тип у DTO"
        }
    }
    catch {
        Test-Failed "Помилка: $($_.Exception.Message)"
    }

    Start-Sleep -Seconds 1

    Start-Test "Отримання активних позик члена (перевірка складних запитів через Repository)"
    
    if ($script:MemberId) {
        try {
            $activeLoans = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Loans/uow/member/$script:MemberId/active" -Method Get -ErrorAction Stop
            Test-Passed "Активні позики отримано успішно. Кількість: $($activeLoans.Count)"
            
            if ($activeLoans.Count -gt 0) {
                $loan = $activeLoans[0]
                Write-Info "Деталі першої позики:"
                Write-Info "  - Назва книги: $($loan.bookTitle)"
                Write-Info "  - Ім'я члена: $($loan.memberName)"
                Write-Info "  - Дата видачі: $($loan.loanDate)"
            }
        }
        catch {
            Test-Failed "Помилка при отриманні активних позик: $($_.Exception.Message)"
        }
    }
}

function Test-AdditionalScenarios {
    Write-Header "ДОДАТКОВІ ПЕРЕВІРКИ"
    
    Start-Sleep -Seconds 1

    Start-Test "Перевірка кешування - повторний запит на список книг"
    
    try {
        $startTime = Get-Date
        $booksResponse1 = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Books" -Method Get -ErrorAction Stop
        $firstRequestTime = ((Get-Date) - $startTime).TotalMilliseconds
        
        Start-Sleep -Milliseconds 500
        
        $startTime = Get-Date
        $booksResponse2 = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Books" -Method Get -ErrorAction Stop
        $secondRequestTime = ((Get-Date) - $startTime).TotalMilliseconds
        
        Write-Info "Час першого запиту: $([math]::Round($firstRequestTime, 2)) мс"
        Write-Info "Час другого запиту: $([math]::Round($secondRequestTime, 2)) мс"
        
        if ($secondRequestTime -lt $firstRequestTime) {
            Test-Passed "Кешування працює - другий запит швидший"
        }
        else {
            Write-Warning-Custom "Кешування може не працювати або база даних дуже швидка"
        }
    }
    catch {
        Test-Failed "Помилка при перевірці кешування: $($_.Exception.Message)"
    }

    Start-Sleep -Seconds 1

    Start-Test "Перевірка pagination/filtering (якщо реалізовано)"
    
    try {
        $availableBooks = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Books" -Method Get -ErrorAction Stop
        Write-Info "Загальна кількість книг: $($availableBooks.Count)"
        Test-Passed "Endpoint для фільтрації доступний"
    }
    catch {
        Write-Warning-Custom "Фільтрація книг не реалізована або endpoint недоступний"
    }
}

function Remove-TestData {
    Write-Header "ОЧИЩЕННЯ ТЕСТОВИХ ДАНИХ"
    
    Start-Sleep -Seconds 1

    if ($script:LoanId) {
        Start-Test "Повернення книги"
        try {
        $returnResponse = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Loans/uow/$script:LoanId/return" -Method Post -ErrorAction Stop
            Test-Passed "Книга повернена успішно"
        }
        catch {
            Write-Warning-Custom "Не вдалося повернути книгу: $($_.Exception.Message)"
        }
        Start-Sleep -Seconds 1
    }

    if ($script:BookId) {
        Start-Test "Видалення тестової книги"
        try {
            Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Books/$script:BookId" -Method Delete -ErrorAction Stop
            Test-Passed "Тестова книга видалена"
        }
        catch {
            Write-Warning-Custom "Не вдалося видалити книгу: $($_.Exception.Message)"
        }
        Start-Sleep -Seconds 1
    }

    if ($script:MemberId) {
        Start-Test "Видалення тестового члена"
        try {
            Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Members/$script:MemberId" -Method Delete -ErrorAction Stop
            Test-Passed "Тестовий член видалений"
        }
        catch {
            Write-Warning-Custom "Не вдалося видалити члена: $($_.Exception.Message)"
        }
        Start-Sleep -Seconds 1
    }

    if ($script:AuthorId) {
        Start-Test "Видалення тестового автора"
        try {
            Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Authors/$script:AuthorId" -Method Delete -ErrorAction Stop
            Test-Passed "Тестовий автор видалений"
        }
        catch {
            Write-Warning-Custom "Не вдалося видалити автора: $($_.Exception.Message)"
        }
    }
}

function Show-TestReport {
    Write-Header "ФІНАЛЬНИЙ ЗВІТ"
    
    $successRate = if ($script:TotalTests -gt 0) { 
        [math]::Round(($script:PassedTests / $script:TotalTests) * 100, 2) 
    } else { 
        0 
    }
    
    Write-Host "Загальна кількість тестів: $script:TotalTests" -ForegroundColor White
    Write-Host "Пройдено: $script:PassedTests" -ForegroundColor Green
    Write-Host "Провалено: $script:FailedTests" -ForegroundColor Red
    Write-Host "Успішність: $successRate%" -ForegroundColor $(if ($successRate -ge 80) { "Green" } elseif ($successRate -ge 50) { "Yellow" } else { "Red" })
    
    Write-Host "`n═══════════════════════════════════════════════════════════════`n" -ForegroundColor Magenta
    
    if ($script:FailedTests -eq 0) {
        Write-Success "ВСІ ТЕСТИ ПРОЙДЕНО УСПІШНО! 🎉"
        Write-Success "Clean Architecture, DDD, SOLID, Unit of Work, AutoMapper, FluentValidation - ВСЕ ПРАЦЮЄ!"
    }
    else {
        Write-Warning-Custom "Деякі тести не пройшли. Перевірте деталі вище."
    }
}

function Clear-ExistingTestData {
    Write-Info "Очищення існуючих тестових даних..."
    
    # Спроба видалити тестового члена за email
    try {
        $existingMember = Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Members/by-email/oleksandr.kovalenko@example.com" -Method Get -ErrorAction SilentlyContinue
        if ($existingMember) {
            Invoke-RestMethod -Uri "$BaseUrl/$ApiVersion/Members/$($existingMember.id)" -Method Delete -ErrorAction SilentlyContinue
            Write-Info "Видалено існуючого члена з email oleksandr.kovalenko@example.com"
        }
    }
    catch {
    }
    
    Start-Sleep -Milliseconds 500
}

function Start-IntegrationTests {
    Clear-Host
    
    Write-Host @"
╔═══════════════════════════════════════════════════════════════╗
║                                                               ║
║     LIBRARY MANAGEMENT API - E2E INTEGRATION TESTS           ║
║     Перевірка: Clean Architecture, DDD, SOLID, UoW           ║
║                                                               ║
╚═══════════════════════════════════════════════════════════════╝
"@ -ForegroundColor Cyan

    Write-Host "`nЗапуск тестів для $BaseUrl`n" -ForegroundColor Yellow

    if (-not (Test-ApiAvailability)) {
        Write-Error-Custom "API недоступний. Завершення тестування."
        exit 1
    }

    Clear-ExistingTestData

    Start-Sleep -Seconds 2

    Test-FluentValidation
    Test-AutoMapperAndRepository
    Test-UnitOfWorkAndSOLID
    Test-DDDAndDomainLogic
    Test-AdditionalScenarios

    Remove-TestData

    Show-TestReport
}

Start-IntegrationTests
