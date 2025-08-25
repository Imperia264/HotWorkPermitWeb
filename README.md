# Hot Work Permit Management System  

[![.NET](https://img.shields.io/badge/.NET-6.0-blueviolet?logo=dotnet)](https://dotnet.microsoft.com/)  
[![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-brightgreen)](https://dotnet.microsoft.com/apps/aspnet)  
[![License](https://img.shields.io/github/license/Imperia264/HotWorkPermitWeb)](https://github.com/Imperia264/HotWorkPermitWeb/blob/main/LICENSE)  
[![GitHub Repo](https://img.shields.io/badge/GitHub-Imperia264%2FHotWorkPermitWeb-black?logo=github)](https://github.com/Imperia264/HotWorkPermitWeb)  

A web-based Hot Work Permit generation tool built with ASP.NET Core MVC and iTextSharp.
It allows users to fill out a digital permit form (General Info, Checklists, Testing Records, Instructions, Signatures) and generates a professionally formatted PDF for compliance and safety documentation.

**1. Features**

1. Dynamic web form for Hot Work Permits.
2. Checklist with Yes/No/NA options (radio buttons).
3. Testing records table (up to 6 entries).
4. Static special instructions and additional info.
5. Signature placeholders.
6. PDF generation with tables, formatting, and embedded images using iTextSharp.

**2. Tech Stack**

Backend: ASP.NET Core MVC (C#)
Frontend: Razor Views 
PDF Generation: iTextSharp
IDE: Visual Studio 2022

**3. Project Structure**
HotWorkPermitWeb/
│── .gitignore
│── HotWorkPermitWeb.sln
│── Program.cs
│── appsettings.json
│
├── Controllers/
│   ├── HomeController.cs
│   └── HotWorkPermitController.cs
│
├── Models/
│   ├── ErrorViewModel.cs
│   ├── HotWorkPermitModel.cs
│   └── PdfGenerator.cs
│
├── Views/
│   ├── Home/
│   │   └── Index.cshtml
│   ├── HotWorkPermit/
│   │   └── Index.cshtml
│   └── Shared/
│       ├── _ViewImports.cshtml
│       └── _ViewStart.cshtml
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   ├── lib/
│   └── favicon.ico
│
└── Content/
    └── black_circle.png

**4. Dependencies**
1. .NET 6.0 SDK or later
2. Visual Studio 2022

**5. Sample Output**

<img width="746" height="826" alt="Screenshot 2025-08-25 115254" src="https://github.com/user-attachments/assets/c5821c3d-3083-4502-a261-7f84ea686870" />
<img width="660" height="832" alt="Screenshot 2025-08-25 115340" src="https://github.com/user-attachments/assets/a7d53704-0f8f-4f5c-a5a0-ce7b7cd1c918" />

**6. Challenges Solved**

1. Rendering radio buttons correctly in HTML + PDF.
2. Embedding images (like black_circle.png).
3. Handling null/empty submissions gracefully.
4. Managing page breaks for multi-section PDF layout.

**7. Future Improvements**

1. Database integration (store and retrieve permits).
2. Authentication & role-based access (Admin, Safety Officer, Worker).
3. Digital signatures.
4. Email integration (send PDF directly to supervisors).

**8. Author**
Shashwat Menon
Internship at L&T Vadodara
Dhirubhai Ambani Institute of ICT
