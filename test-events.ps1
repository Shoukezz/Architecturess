param(
  [string]$BaseUrl = "http://localhost:5000",
  [switch]$Insecure
)

$ErrorActionPreference = "Stop"

if ($Insecure) {
  try {
    add-type @"
using System.Net;
using System.Security.Cryptography.X509Certificates;
public static class SSLHandler {
    public static bool IgnoreCertValidation(object sender, X509Certificate cert, X509Chain chain, System.Net.Security.SslPolicyErrors errors) { return true; }
}
"@
    [System.Net.ServicePointManager]::ServerCertificateValidationCallback = { param($s,$c,$ch,$e) [SSLHandler]::IgnoreCertValidation($s,$c,$ch,$e) }
  } catch {}
}

function Invoke-RestJson {
  param(
    [Parameter(Mandatory=$true)][string]$Method,
    [Parameter(Mandatory=$true)][string]$Uri,
    [string]$Body = $null
  )
  try {
    if ($null -ne $Body -and $Body -ne "") {
      return Invoke-RestMethod -Method $Method -Uri $Uri -Body $Body -ContentType "application/json; charset=utf-8"
    } else {
      return Invoke-RestMethod -Method $Method -Uri $Uri
    }
  } catch {
    $ex = $_.Exception
    $resp = $ex.Response
    $details = ""
    if ($resp -and $resp.GetResponseStream) {
      $reader = New-Object System.IO.StreamReader($resp.GetResponseStream())
      $details = $reader.ReadToEnd()
    }
    Write-Host "HTTP ERROR: $($ex.Message)" -ForegroundColor Red
    if ($details) { Write-Host "Response body:" -ForegroundColor Yellow; Write-Host $details }
    throw
  }
}

function Wait-Api {
  param([string]$Url, [int]$TimeoutSec = 20)
  $deadline = (Get-Date).AddSeconds($TimeoutSec)
  while ((Get-Date) -lt $deadline) {
    try {
      Invoke-RestJson -Method GET -Uri "$Url/api/Authors" | Out-Null
      return
    } catch { Start-Sleep -Milliseconds 800 }
  }
  throw "API not ready at $Url"
}

Write-Host "=== TEST: Event Driven (Loan/Return) ===" -ForegroundColor Cyan
Write-Host "BaseUrl: $BaseUrl" -ForegroundColor DarkGray

Wait-Api -Url $BaseUrl

# 1) Create Author
Write-Host "`n[1] Creating Author..." -ForegroundColor Green
$authorJson = @"
{
  "id": 0,
  "firstName": "Іван",
  "lastName": "Франко",
  "biography": "Український письменник",
  "birthDate": "1856-08-27T00:00:00"
}
"@
$author = Invoke-RestJson -Method POST -Uri "$BaseUrl/api/Authors" -Body $authorJson
$authorId = $author.id
Write-Host "AuthorId: $authorId" -ForegroundColor DarkGray

# 2) Create Book
Write-Host "`n[2] Creating Book..." -ForegroundColor Green
$bookJson = @"
{
  "id": 0,
  "title": "Захар Беркут (EDD)",
  "authorId": $authorId,
  "authorName": "",
  "isbn": "978-966-03-6789-3",
  "publishedYear": 1883,
  "genre": "Роман",
  "totalCopies": 2,
  "availableCopies": 2
}
"@
$book = Invoke-RestJson -Method POST -Uri "$BaseUrl/api/Books" -Body $bookJson
$bookId = $book.id
Write-Host "BookId: $bookId, Copies: $($book.availableCopies)/$($book.totalCopies)" -ForegroundColor DarkGray

# 3) Create Member
Write-Host "`n[3] Creating Member..." -ForegroundColor Green
$memberJson = @"
{
  "id": 0,
  "firstName": "Олена",
  "lastName": "Шевченко",
  "email": "olena@example.com",
  "phoneNumber": "+380671234567",
  "registrationDate": "2024-01-01T00:00:00"
}
"@
$member = Invoke-RestJson -Method POST -Uri "$BaseUrl/api/Members" -Body $memberJson
$memberId = $member.id
Write-Host "MemberId: $memberId" -ForegroundColor DarkGray

# 4) Read initial copies
$bookBefore = Invoke-RestJson -Method GET -Uri "$BaseUrl/api/Books/$bookId"
$startAvail = $bookBefore.availableCopies
Write-Host "`n[4] Initial availableCopies: $startAvail" -ForegroundColor DarkGray

# 5) Create Loan (expect [NOTIFY] in API console)
Write-Host "`n[5] Creating Loan (expect [NOTIFY] Book loaned in API console)..." -ForegroundColor Green
$loanJson = @"
{
  "bookId": $bookId,
  "memberId": $memberId
}
"@
$loan = Invoke-RestJson -Method POST -Uri "$BaseUrl/api/Loans" -Body $loanJson
$loanId = $loan.id
Write-Host "LoanId: $loanId, Due: $($loan.dueDate)" -ForegroundColor DarkGray

# 6) Verify decreased copies
$bookAfterLoan = Invoke-RestJson -Method GET -Uri "$BaseUrl/api/Books/$bookId"
$afterLoanAvail = $bookAfterLoan.availableCopies
if ($afterLoanAvail -ne ($startAvail - 1)) {
  throw "availableCopies after loan expected $($startAvail - 1), got $afterLoanAvail"
} else {
  Write-Host "PASS: availableCopies decreased to $afterLoanAvail" -ForegroundColor Green
}

# 7) Active loans
$activeLoans = Invoke-RestJson -Method GET -Uri "$BaseUrl/api/Loans/active"
Write-Host "Active loans: $($activeLoans.Count)" -ForegroundColor DarkGray

# 8) Return Loan (expect [NOTIFY] in API console)
Write-Host "`n[8] Returning Loan (expect [NOTIFY] Book returned in API console)..." -ForegroundColor Green
Invoke-RestJson -Method PUT -Uri "$BaseUrl/api/Loans/$loanId/return" | Out-Null

# 9) Verify restored copies
$bookAfterReturn = Invoke-RestJson -Method GET -Uri "$BaseUrl/api/Books/$bookId"
$afterReturnAvail = $bookAfterReturn.availableCopies
if ($afterReturnAvail -ne $startAvail) {
  throw "availableCopies after return expected $startAvail, got $afterReturnAvail"
} else {
  Write-Host "PASS: availableCopies restored to $afterReturnAvail" -ForegroundColor Green
}

# 10) Verify loan status
$loanCheck = Invoke-RestJson -Method GET -Uri "$BaseUrl/api/Loans/$loanId"
if (-not $loanCheck.isReturned) {
  throw "loan should be returned"
} else {
  Write-Host "PASS: loan is returned at $($loanCheck.returnDate)" -ForegroundColor Green
}

Write-Host "`n=== DONE ===" -ForegroundColor Cyan
Write-Host "✓ Event Driven Design працює!" -ForegroundColor Green
Write-Host "✓ Перевірте консоль WebAPI на [NOTIFY] Book loaned / Book returned" -ForegroundColor Yellow
