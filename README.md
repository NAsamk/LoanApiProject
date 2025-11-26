აი, უფრო ოფიციალური, სუფთა და პროფესიონალური დოკუმენტაცია, ზედმეტი ემოჯიებისა და გადატვირთული ტექსტის გარეშე.

შეგიძლია პირდაპირ დააკოპირო README.md ფაილში:

LoanApp API
LoanApp არის RESTful ვებ-სერვისი სესხების მართვისა და ადმინისტრირებისთვის. სისტემა უზრუნველყოფს მომხმარებლის რეგისტრაციას, ავტორიზაციას და სასესხო განაცხადების დამუშავებას.

ტექნოლოგიური სტეკი
პროექტი აგებულია .NET 8 პლატფორმაზე შემდეგი ტექნოლოგიების გამოყენებით:

ASP.NET Core Web API - ძირითადი ფრეიმვორკი.

Entity Framework Core - ORM მონაცემთა ბაზასთან სამუშაოდ (Code-First).

SQL Server - მონაცემთა ბაზა.

JWT (JSON Web Token) - უსაფრთხოება და ავტორიზაცია.

Serilog - ლოგირების სისტემა (ფაილი/ბაზა).

FluentValidation - შემოსული მონაცემების ვალიდაცია.

Swagger UI - API ინტერფეისის დოკუმენტაცია.

გაშვების ინსტრუქცია
კლონირება: ჩამოტვირთეთ რეპოზიტორია.

კონფიგურაცია: ფაილში appsettings.json, სექციაში ConnectionStrings, გაწერეთ თქვენი SQL Server-ის მისამართი.

ბაზის შექმნა: გახსენით ტერმინალი პროექტის დირექტორიაში და გაუშვით ბრძანება:

PowerShell

dotnet ef database update
გაშვება: დააჭირეთ F5 ან გამოიყენეთ ბრძანება dotnet run.

ავტორიზაცია
API იყენებს Bearer Token აუთენტიფიკაციას. დაცულ მეთოდებთან წვდომისთვის საჭიროა ჰედერში ტოკენის გატანება.

ფორმატი: Authorization: Bearer <თქვენი_ტოკენი>

Swagger-ში ტესტირებისას დააჭირეთ ღილაკს Authorize და შეიყვანეთ ტოკენი Bearer პრეფიქსით (მაგ: Bearer eyJhbGciOi...).

API მეთოდები
Authentication (ავტორიზაცია)
POST /api/Auth/register
ახალი მომხმარებლის რეგისტრაცია.

Request Body:

JSON

{
  "firstName": "სახელი",
  "lastName": "გვარი",
  "username": "მომხმარებელი",
  "email": "email@example.com",
  "password": "Password123!",
  "age": 25,
  "monthlyIncome": 1500
}
POST /api/Auth/login
სისტემაში შესვლა და JWT ტოკენის მიღება.

Request Body:

JSON

{
  "username": "მომხმარებელი",
  "password": "Password123!"
}
Loans (სესხები)
(საჭიროებს ავტორიზაციას)

POST /api/Loan
ახალი სესხის მოთხოვნა. სტატუსი ავტომატურად ენიჭება: Processing.

Request Body:

JSON

{
  "amount": 5000,
  "periodMonths": 12,
  "currency": "GEL",
  "loanType": 1
}
GET /api/Loan/my-loans
აბრუნებს ავტორიზებული მომხმარებლის სესხების ისტორიას.

მონაცემთა ტიპები (Enums)
სისტემაში გამოყენებული რიცხვითი მნიშვნელობები:

LoanType (სესხის ტიპი):

1 - FastLoan (სწრაფი სესხი)

2 - AutoLoan (ავტო სესხი)

3 - Installment (განვადება)

LoanStatus (სტატუსი):

1 - Processing (განხილვაში)

2 - Approved (დამტკიცებული)

3 - Rejected (უარყოფილი)
