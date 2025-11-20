$baseUrl = "http://localhost:5000/api"

Write-Host "=== ТЕСТУВАННЯ БІБЛІОТЕКИ ===" -ForegroundColor Cyan

# 1. Отримати всіх авторів
Write-Host "`n1. Отримання всіх авторів..." -ForegroundColor Green
$authors = Invoke-RestMethod -Uri "$baseUrl/Authors" -Method Get
Write-Host "Знайдено авторів: $($authors.Count)"
$authors | Format-Table Id, FirstName, LastName, BirthDate

# 2. Отримати всі книги
Write-Host "`n2. Отримання всіх книг..." -ForegroundColor Green
$books = Invoke-RestMethod -Uri "$baseUrl/Books" -Method Get
Write-Host "Знайдено книг: $($books.Count)"
$books | Format-Table Id, Title, AuthorName, Genre, AvailableCopies

# 3. Отримати всіх членів
Write-Host "`n3. Отримання всіх членів бібліотеки..." -ForegroundColor Green
$members = Invoke-RestMethod -Uri "$baseUrl/Members" -Method Get
Write-Host "Знайдено членів: $($members.Count)"
$members | Format-Table Id, FirstName, LastName, Email

# 4. Створити нового автора
Write-Host "`n4. Створення нового автора..." -ForegroundColor Green
$newAuthor = @{
    firstName = "Іван"
    lastName = "Франко"
    biography = "Український письменник, поет"
    birthDate = "1856-08-27"
} | ConvertTo-Json

$author = Invoke-RestMethod -Uri "$baseUrl/Authors" -Method Post -Body $newAuthor -ContentType "application/json"
Write-Host "Створено автора з ID: $($author.id)"

# 5. Створити нову книгу
Write-Host "`n5. Створення нової книги..." -ForegroundColor Green
$newBook = @{
    title = "Захар Беркут"
    authorId = $author.id
    isbn = "978-966-03-6789-3"
    publishedYear = 1883
    genre = "Історичний роман"
    totalCopies = 4
    availableCopies = 4
} | ConvertTo-Json

$book = Invoke-RestMethod -Uri "$baseUrl/Books" -Method Post -Body $newBook -ContentType "application/json"
Write-Host "Створено книгу з ID: $($book.id)"

# 6. Створити нового члена
Write-Host "`n6. Створення нового члена бібліотеки..." -ForegroundColor Green
$newMember = @{
    firstName = "Марія"
    lastName = "Коваленко"
    email = "maria@example.com"
    phoneNumber = "+380679876543"
} | ConvertTo-Json

$member = Invoke-RestMethod -Uri "$baseUrl/Members" -Method Post -Body $newMember -ContentType "application/json"
Write-Host "Створено члена з ID: $($member.id)"

# 7. Взяти книгу в оренду
Write-Host "`n7. Оформлення оренди книги..." -ForegroundColor Green
$loanRequest = @{
    bookId = 1
    memberId = $member.id
} | ConvertTo-Json

$loan = Invoke-RestMethod -Uri "$baseUrl/Loans" -Method Post -Body $loanRequest -ContentType "application/json"
Write-Host "Створено оренду з ID: $($loan.id)"
Write-Host "Книга: $($loan.bookTitle)"
Write-Host "Член: $($loan.memberName)"
Write-Host "Дата оренди: $($loan.loanDate)"
Write-Host "Дата повернення: $($loan.dueDate)"

# 8. Перевірити доступні книги
Write-Host "`n8. Перевірка доступних книг..." -ForegroundColor Green
$availableBooks = Invoke-RestMethod -Uri "$baseUrl/Books" -Method Get
$availableBooks | Where-Object { $_.availableCopies -gt 0 } | Format-Table Title, AvailableCopies

# 9. Отримати активні оренди
Write-Host "`n9. Отримання активних оренд..." -ForegroundColor Green
$activeLoans = Invoke-RestMethod -Uri "$baseUrl/Loans/active" -Method Get
Write-Host "Активних оренд: $($activeLoans.Count)"
$activeLoans | Format-Table BookTitle, MemberName, LoanDate, DueDate

# 10. Повернути книгу
Write-Host "`n10. Повернення книги..." -ForegroundColor Green
Invoke-RestMethod -Uri "$baseUrl/Loans/$($loan.id)/return" -Method Put
Write-Host "Книгу повернено успішно!"

# 11. Перевірити що книга повернена
Write-Host "`n11. Перевірка повернення книги..." -ForegroundColor Green
$returnedLoan = Invoke-RestMethod -Uri "$baseUrl/Loans/$($loan.id)" -Method Get
Write-Host "Статус повернення: $($returnedLoan.isReturned)"
Write-Host "Дата повернення: $($returnedLoan.returnDate)"

Write-Host "`n=== ТЕСТУВАННЯ ЗАВЕРШЕНО ===" -ForegroundColor Cyan
