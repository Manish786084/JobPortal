# JobPortal

A modern Job Portal web application built using **ASP.NET**, **C#**, and **SQL Server**. The platform connects job seekers and employers, allowing users to search and apply for jobs while recruiters can manage job postings and applications. The project also includes **AI-powered support features** to enhance the user experience.

## 🚀 Features

### For Job Seekers
- User registration and login
- Create and manage profile
- Upload resume/CV
- Search jobs by keyword, location, and category
- Apply for jobs online
- Track application status
- Save favorite jobs

### For Employers
- Employer registration and authentication
- Create, update, and delete job postings
- View candidate applications
- Manage recruitment process
- Search candidate profiles

### AI-Powered Features
- AI-based job recommendations
- Resume analysis and suggestions
- Skill matching with job requirements
- Smart job search assistance
- AI chatbot support for users

### Admin Panel
- Manage users and employers
- Manage job listings
- Monitor applications
- Dashboard with analytics and reports
- System configuration management

---

## 🛠️ Technology Stack

### Backend
- ASP.NET
- C#
- SQL Server
- Entity Framework (Optional)

### Frontend
- HTML5
- CSS3
- JavaScript
- Bootstrap
- jQuery

### Database
- Microsoft SQL Server

### AI Integration
- AI-powered recommendation engine
- Resume parsing and analysis
- Intelligent chatbot support

---

## 📂 Project Structure

```
JobPortal/
│
├── Controllers/
├── Models/
├── Views/
│   ├── Home/
│   ├── Account/
│   ├── Jobs/
│   ├── Employer/
│   └── Admin/
│
├── Scripts/
│   ├── JavaScript
│   └── jQuery
│
├── Content/
│   ├── CSS
│   ├── Bootstrap
│   └── Images
│
├── Database/
│   └── SQL Scripts
│
├── AI/
│   ├── Recommendation Engine
│   └── Resume Analyzer
│
└── README.md
```

---

## ⚙️ Installation

### Prerequisites

- Visual Studio 2022 or later
- .NET Framework / .NET SDK
- SQL Server
- SQL Server Management Studio (SSMS)

### Setup Steps

1. Clone the repository:

```bash
git clone https://github.com/yourusername/jobportal.git
```

2. Open the solution in Visual Studio.

3. Create a database in SQL Server.

4. Execute the SQL scripts from the `Database` folder.

5. Update the connection string in:

```xml
Web.config
```

Example:

```xml
<connectionStrings>
  <add name="JobPortalDB"
       connectionString="Server=YOUR_SERVER;
       Database=JobPortalDB;
       Trusted_Connection=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

6. Build and run the application.

---

## 📸 Screenshots

### Home Page
- Job listings
- Search functionality
- Featured companies

### Job Seeker Dashboard
- Profile management
- Resume upload
- Application tracking

### Employer Dashboard
- Job management
- Applicant tracking
- Recruitment tools

### Admin Dashboard
- User management
- Analytics
- System monitoring

---

## 🔒 Security Features

- Authentication and Authorization
- Password Hashing
- Role-Based Access Control (RBAC)
- Input Validation
- SQL Injection Protection
- Session Management

---

## 📈 Future Enhancements

- Email notifications
- Video interview integration
- AI interview preparation
- Mobile application
- Advanced analytics dashboard
- Multi-language support

---

## 🤝 Contributing

Contributions are welcome.

1. Fork the repository
2. Create your feature branch

```bash
git checkout -b feature/new-feature
```

3. Commit your changes

```bash
git commit -m "Add new feature"
```

4. Push to the branch

```bash
git push origin feature/new-feature
```

5. Open a Pull Request

---

## 📄 License

This project is licensed under the MIT License.

---

## 👨‍💻 Author

**Manish**

Developed using ASP.NET, C#, SQL Server, Bootstrap, jQuery, and AI-powered features to provide a complete job recruitment platform.
