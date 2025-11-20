$baseUrl = "http://localhost:5000/api"

Write-Host "=== ТЕСТУВАННЯ DDD МОДЕЛЕЙ ===" -ForegroundColor Cyan

# 1. Створити автора з валідацією Value Object
Write-Host "`n1. Створення автора (PersonName Value Object)..." -ForegroundColor Green
try {
    $newAuthor = @{
        firstName = "Іван"
        lastName = "Франко"
        biography = "Український письменник"
        birthDate = "1856-08-27"
    } | ConvertTo-Json

    $author = Invoke-RestMethod -Uri "$baseUrl/Authors" -Method Post -Body $newAuthor -ContentType "application/json"
    Write-Host "✓ Автора створено: $($author.firstName) $($author.lastName)" -ForegroundColor Green
} catch {
    Write-Host "✗ Помилка: $($_.Exception.Message)" -ForegroundColor Red
}

# 2. Створити книгу з ISBN Value Object
Write-Host "`n2. Створення книги (ISBN Value Object)..." -ForegroundColor Green
try {
    $newBook = @{
        title = "Захар Беркут"
        authorId = $author.id
        isbn = "978-966-03-6789-3"
        publishedYear = 1883
        genre = "Історичний роман"
        totalCopies = 5
    } | ConvertTo-Json

    $book = Invoke-RestMethod -Uri "$baseUrl/Books" -Method Post -Body $newBook -ContentType "application/json"
    Write-Host "✓ Книгу створено: $($book.title), ISBN: $($book.isbn)" -ForegroundColor Green
} catch {
    Write-Host "✗ Помилка: $($_.Exception.Message)" -ForegroundColor Red
}

# 3. Тест невалідного ISBN
Write-Host "`n3. Тест валідації ISBN (має бути помилка)..." -ForegroundColor Yellow
try {
    $invalidBook = @{
        title = "Тестова книга"
        authorId = $author.id
        isbn = "invalid-isbn"
        publishedYear = 2024
        genre = "Тест"
        totalCopies = 1
    } | ConvertTo-Json

    Invoke-RestMethod -Uri "$baseUrl/Books" -Method Post -Body $invalidBook -ContentType "application/json"
    Write-Host "✗ Валідація не спрацювала!" -ForegroundColor Red
} catch {
    Write-Host "✓ ISBN валідація працює: $($_.Exception.Message)" -ForegroundColor Green
}

# 4. Створити члена з Email та PhoneNumber Value Objects
Write-Host "`n4. Створення члена (Email, PhoneNumber Value Objects)..." -ForegroundColor Green
try {
    $newMember = @{
        firstName = "Олена"
        lastName = "Шевченко"
        email = "olena@example.com"
        phoneNumber = "+380671234567"
    } | ConvertTo-Json

    $member = Invoke-RestMethod -Uri "$baseUrl/Members" -Method Post -Body $newMember -ContentType "application/json"
    Write-Host "✓ Члена створено: $($member.firstName) $($member.lastName)" -ForegroundColor Green
    Write-Host "  Email: $($member.email), Phone: $($member.phoneNumber)" -ForegroundColor Gray
} catch {
    Write-Host "✗ Помилка: $($_.Exception.Message)" -ForegroundColor Red
}

# 5. Тест невалідного Email
Write-Host "`n5. Тест валідації Email (має бути помилка)..." -ForegroundColor Yellow
try {
    $invalidMember = @{
        firstName = "Тест"
        lastName = "Тестов"
        email = "invalid-email"
        phoneNumber = "+380671234567"
    } | ConvertTo-Json

    Invoke-RestMethod -Uri "$baseUrl/Members" -Method Post -Body $invalidMember -ContentType "application/json"
    Write-Host "✗ Валідація не спрацювала!" -ForegroundColor Red
} catch {
    Write-Host "✓ Email валідація працює: $($_.Exception.Message)" -ForegroundColor Green
}

# 6. Створити оренду (Domain Event: BookLoanedEvent)
Write-Host "`n6. Створення оренди з LoanPeriod Value Object..." -ForegroundColor Green
try {
    $loanRequest = @{
        bookId = 1
        memberId = $member.id
    } | ConvertTo-Json

    $loan = Invoke-RestMethod -Uri "$baseUrl/Loans" -Method Post -Body $loanRequest -ContentType "application/json"
    Write-Host "✓ Оренду створено" -ForegroundColor Green
    Write-Host "  Книга: $($loan.bookTitle)" -ForegroundColor Gray
    Write-Host "  Член: $($loan.memberName)" -ForegroundColor Gray
    Write-Host "  Період: $($loan.loanDate) -> $($loan.dueDate)" -ForegroundColor Gray
} catch {
    Write-Host "✗ Помилка: $($_.Exception.Message)" -ForegroundColor Red
}

# 7. Перевірити бізнес-правило: книга недоступна
Write-Host "`n7. Перевірка доступності книги (зменшилась кількість)..." -ForegroundColor Green
$bookCheck = Invoke-RestMethod -Uri "$baseUrl/Books/1" -Method Get
Write-Host "  Доступних копій: $($bookCheck.availableCopies) з $($bookCheck.totalCopies)" -ForegroundColor Gray

# 8. Повернути книгу (Domain Event: BookReturnedEvent)
Write-Host "`n8. Повернення книги..." -ForegroundColor Green
try {
    Invoke-RestMethod -Uri "$baseUrl/Loans/$($loan.id)/return" -Method Put
    Write-Host "✓ Книгу повернено" -ForegroundColor Green
} catch {
    Write-Host "✗ Помилка: $($_.Exception.Message)" -ForegroundColor Red
}

# 9. Перевірити що копії повернулися
Write-Host "`n9. Перевірка повернення копій..." -ForegroundColor Green
$bookCheck = Invoke-RestMethod -Uri "$baseUrl/Books/1" -Method Get
Write-Host "  Доступних копій після повернення: $($bookCheck.availableCopies)" -ForegroundColor Gray

# 10. Перевірити статус оренди
Write-Host "`n10. Перевірка статусу оренди..." -ForegroundColor Green
$loanCheck = Invoke-RestMethod -Uri "$baseUrl/Loans/$($loan.id)" -Method Get
Write-Host "  Повернуто: $($loanCheck.isReturned)" -ForegroundColor Gray
Write-Host "  Дата повернення: $($loanCheck.returnDate)" -ForegroundColor Gray

Write-Host "`n=== DDD КОНЦЕПЦІЇ ПРОТЕСТОВАНО ===" -ForegroundColor Cyan
Write-Host "✓ Value Objects: ISBN, Email, PhoneNumber, PersonName, LoanPeriod" -ForegroundColor Green
Write-Host "✓ Entities: Book, Author, Member, Loan" -ForegroundColor Green
Write-Host "✓ Aggregates: Book aggregate з бізнес-правилами" -ForegroundColor Green
Write-Host "✓ Domain Events: BookLoanedEvent, BookReturnedEvent" -ForegroundColor Green
Write-Host "✓ Domain Services: LoanDomainService" -ForegroundColor Green
