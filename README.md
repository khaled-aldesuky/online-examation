# Online Exam Platform (MVC)

[![](https://img.shields.io/badge/build-passing-brightgreen)]
[![](https://img.shields.io/badge/license-MIT-blue)]
[![](https://img.shields.io/badge/version-1.0.0-informational)]

A web-based exam platform built on the **.NET MVC** architecture. It supports **Admin** and **Student** roles, featuring secure authentication, comprehensive exam management, scheduling, and tracking of student submissions.


## Key Features

* **Secure Authentication:** Secure login and registration system using [ASP.NET Core Identity] with clear role separation.
* **Admin Dashboard:**
    * Full management of students (Create, Read, Update, Delete).
    * Create and manage subjects or exam categories.
    * Monitor results and view analytics.
* **Exam Management:**
    * Create new exams with various question types (e.g., MCQ, True/False, Essay).
    * Assign points/grades to each question.
    * Edit and delete existing exams.
* **Exam Scheduling:**
    * Set precise start and end times for exams.
    * Assign exams to specific students or groups.
* **Student Interface:**
    * View available and scheduled exams.
    * A clean interface for submitting exam answers (Student Submissions), complete with a timer.
    * Review grades and results after they are published by the admin.

---

## Tech Stack

| Category | Technology |
| :--- | :--- |
| **Platform** | `[NET 7 MVC]` |
| **Database** | `[SQL Server]` |
| **Authentication** | `[ASP.NET Core Identity]` |
| **Frontend Styling** | `[Bootstrap 5]` |

---

## Getting Started

Follow these steps to get a local copy of the project up and running for development and testing purposes.

### Prerequisites

Ensure you have the following tools installed on your machine:
* `[e.g., .NET 7 SDK]`
* `[e.g., SQL Server Management Studio or equivalent]`
* `[Any other necessary tools, e.g., Git]`

### Installation & Setup

1.  **Clone the repo:**
    ```sh
    git clone https://github.com/khaled-aldesuky/online-examation.git
    cd online-examation
    ```

2.  **Configure Environment:**
    * Open `appsettings.Development.json`.
    * Update the `ConnectionStrings` section with your database credentials.

3.  **Install Dependencies:**
    ```sh
    dotnet restore
    ```

4.  **Apply Database Migrations:**
    (This will create the database and tables based on your models)
    ```sh
    dotnet ef database update
    ```

---

## Running the Project

1.  **Run the application:**
    ```sh
    dotnet run
    ```
    *(The project will now be running on `https://localhost:7001` or `http://localhost:5001`)*

2.  Open your browser and navigate to the address provided in the console.

---

## Usage / Roles

After running the project, you can use these demo accounts (or create your own):

### 1. Admin Account
* **Email:** `admin@example.com`
* **Password:** `Admin123!`
* **Permissions:** Can access the admin dashboard, create exams, and review student submissions.

### 2. Student Account
* **Email:** `student@example.com`
* **Password:** `Student123!`
* **Permissions:** Can only view and take assigned exams.

---

## Contributing

Contributions are what make the open-source community such an amazing place to learn, inspire, and create. Any contributions you make are **greatly appreciated**.

1.  Fork the Project.
2.  Create your Feature Branch (`git checkout -b feature/AmazingFeature`).
3.  Commit your Changes (`git commit -m 'Add some AmazingFeature'`).
4.  Push to the Branch (`git push origin feature/AmazingFeature`).
5.  Open a Pull Request.

---

## License

Distributed under the [MIT] License. See `LICENSE.md` for more information.

---

## Contact

**Khaled Ibrahem**

* **Email:** `khaled.aldesuky@gmail.com`
* **LinkedIn:** [khaledaldesuky](https://www.linkedin.com/in/khaledaldesuky/)
* **GitHub:** [khaled-aldesuky](https://github.com/khaled-aldesuky)
