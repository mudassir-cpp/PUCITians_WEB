# PUCITians

Student: Mudassir Ashraf  
Roll: BSEF24M015

D1 static pages are the html files in the repo root.  
The MVC app is in the `PUCITians_WEB` folder.  
D3 is the same MVC app running on local IIS.

## Run (dev)

```
cd PUCITians_WEB
dotnet run
```

## Tests

```
dotnet test PUCITians_WEB.Tests/PUCITians_WEB.Tests.csproj
```

Repository CRUD tests cover add, read, update, and delete.

## Logins

Password for every seeded account: Password@123

- Student: student@pucit.edu.pk, roll BSEF24M015
- Admin: admin@pucit.edu.pk
- Coordinator: coordinator@pucit.edu.pk

Faculty logins use the timetable name, lowercased, with spaces turned into dots. Example: Dr. Shuja ur Rehman Baig is `dr.shuja.ur.rehman.baig@pucit.edu.pk`.

A student roll number looks like `BSEF24M015`. On login, the student is joined to the matching Fall 2026 classes. `M` is morning, `A` is afternoon.

Signup needs an @pucit.edu.pk email.

## D3 — IIS

URL: http://localhost:8085

- Publish folder: `C:\Publish\PUCITians`
- Site / app pool: PUCITians
- Port: 8085
- Screenshots: `D3/screenshots`

## Azure

See `azure.md`.
