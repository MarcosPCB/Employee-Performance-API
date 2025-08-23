# Employee Performance API

## Project Overview

This project is a .NET REST API that centralizes employee performance data and projects when each person should reach their next role. The API is designed to feed a front-end dashboard and is used by four profiles: Manager, Director, Collaborator, and HR/People Analytics.

## Features

-   Returns employee performance data, history scores, and other indicators.
-   Calculates, on-the-fly, each person's growth potential and how long they will need to wait until it is ready for the next position.
-   Enforces role-based access rules for manager, director, collaborator, and HR users.
-   Uses a SQL Server database to store all relevant information.
-   Includes a minimal front-end to demonstrate the growth potential.
-   Uses authenticated routes for sensitive data.

## Requirements

-   [.NET 8 SDK](https://dotnet.microsoft.com/download)
-   [Entity Framework Core Tools](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)
-   [Docker](https://www.docker.com/)
-   [Docker Compose](https://docs.docker.com/compose/)

## Getting Started

1.  **Clone the repository.**
    ```bash
    git clone https://github.com/MarcosPCB/Employee-Performance-API.git
    ```
2.  **Start the SQL Server container:**
    ```bash
    docker-compose -f test/docker/sql-server/docker-compose.yml up -d
    ```
    > **Note:** The `docker-compose.yml` file for the SQL Server container does not have a volume attached to it. This is intentional, as the database is seeded with test data and is not meant to be persistent.
3.  **Apply the database migrations:**
    You can use the `apply-migrations.bat` or `apply-migrations.sh` script, or run the command manually:
    ```bash
    dotnet ef database update --project App/EPAPI.csproj
    ```
    The database is seeded with all the necessary data to test the application.
4.  **Run the project:**
    You can use the `run-project.bat` or `run-project.sh` script, or run the command manually:
    ```bash
    dotnet run --project App/EPAPI.csproj
    ```

## Running the Tests

To run all the tests (unit and integration), you can use the `run-all-tests.bat` script in the root of the project:

```batch
run-all-tests.bat
```

This script will:
1.  Start the Docker container for the SQL Server database.
2.  Run all the tests in the solution.
3.  Stop the Docker container.

To run the tests individually, you can use the `dotnet test` command:

-   **Unit Tests:**
    ```bash
    dotnet test UnitTests/EPAPI.Tests.csproj
    ```
-   **Integration Tests:**
    ```bash
    dotnet test IntegrationTests/EPAPI.IntegrationTests.csproj
    ```

## Dockerization

The project includes a `Dockerfile` to containerize the application and a `docker-compose.yml` file to orchestrate the services.

To build the Docker image, you can use the following command:
```bash
docker build .
```

To run the application using Docker, you can use the following command:

```bash
docker-compose up -d
```

This will run the API image and start the SQL Server container. The `docker-compose.yml` file is configured to handle everything for you.

> **Note:** The App container takes approximately 30 seconds to start up.

> **Note:** The `docker-compose.yml` file for the SQL Server container does not have a volume attached to it. This is intentional, as the database is seeded with test data and is not meant to be persistent.

## API Endpoints

### Authentication

-   `POST /api/Auth/Login`: Authenticates a user and returns a JWT.
-   `POST /api/Auth/Register`: Registers a new user.

### User

-   `GET /api/User/profile`: Returns the profile of the authenticated user.
-   `GET /api/User/users`: Returns a list of all users (Admin and HR roles only).

### Employee

-   `GET /api/employee/all`: Returns a list of all employees.
-   `GET /api/employee/{employeeId}`: Returns a specific employee by their ID.
-   `POST /api/employee/create`: Creates a new employee.
-   `PUT /api/employee/{employeeId}/attach-user/{userId}`: Attaches a user to an employee.

### Performance

-   `GET /api/Performance/employee/{employeeId}/history`: Returns the performance history of an employee.
-   `GET /api/Performance/employee/{employeeId}/current-score`: Returns the current average score of an employee.
-   `GET /api/Performance/employee/{employeeId}/growth-potential`: Returns the growth potential of an employee.
-   `GET /api/Performance/employee/{employeeId}/time-to-next-role`: Returns the estimated time in months for an employee to reach the next job level.

## Swagger Documentation

The API documentation is available through Swagger UI. Once the application is running, you can access the documentation at the following URL:

[http://localhost:5145/swagger/index.html](http://localhost:5145/swagger/index.html)

The Swagger UI allows you to explore the API endpoints, view the request and response models, and test the endpoints directly from your browser.

## Frontend

The project includes a minimal frontend to demonstrate the growth potential of an employee. The frontend is a simple HTML page that uses JavaScript to fetch and display the data from the API.

To use the frontend, you need to:
1.  Run the application.
2.  In the browser, access [http://localhost:5145/index.html](http://localhost:5145/index.html)

## Growth Calculation

### Mathematical Formulas

-   **Growth Potential:**
    ```
    Growth Potential = Target Score for Next Job Level - Current Average Score
    ```
-   **Time to Next Role:**
    ```
    Cycles Needed = Ceiling((Target Score for Next Job Level - Current Average Score) / Improvement per Cycle)
    Time to Next Role (in months) = Cycles Needed * Review Cycle (in months)
    ```

### Business Assumptions

-   An employee can improve by up to **2 frequency points** per review cycle.
-   The default review cycle is **6 months**.

### Career Track Weights

The calculation of the current average score takes into account the weight of each evaluation category for a specific career track. The weights are defined in the `SeedData.cs` file and are based on the following assumptions:

-   **Technical Track:**
    -   Technical Quality: 60%
    -   Business Insight: 20%
    -   Teamwork & Collaboration: 10%
    -   Personal Development: 7%
    -   Leadership / Management: 3%
-   **Management Track:**
    -   Leadership / Management: 60%
    -   Business Insight: 20%
    -   Teamwork & Collaboration: 7%
    -   Personal Development: 10%
    -   Technical Quality: 3%

#### Rationale for the Weights

The weights are just an example and can be adjusted to fit the company's needs. The rationale for the chosen weights is based on the importance of each category for each career track:

-   **Technical Track:**
    -   **Technical Quality (60%):** This is the most important category for a technical role, as it reflects the employee's ability to produce high-quality code and technical solutions.
    -   **Business Insight (20%):** It's important for technical employees to understand the business context of their work, so they can make better technical decisions.
    -   **Teamwork & Collaboration (10%):** Technical employees usually work in teams, so it's important for them to be able to collaborate effectively with their colleagues.
    -   **Personal Development (7%):** Continuous learning is important for technical roles, as the technology landscape is constantly changing.
    -   **Leadership / Management (3%):** This is less important for non-management technical roles, but it's still valuable for senior employees who might mentor junior developers.
-   **Management Track:**
    -   **Leadership / Management (60%):** This is the most important category for a management role, as it reflects the employee's ability to lead and manage a team.
    -   **Business Insight (20%):** Managers need to have a good understanding of the business to make strategic decisions.
    -   **Teamwork & Collaboration (7%):** Managers need to be able to collaborate effectively with their own team and with other teams in the organization.
    -   **Personal Development (10%):** Managers need to continuously develop their leadership and management skills.
    -   **Technical Quality (3%):** While managers in technical departments might not be writing code, a basic understanding of the technical aspects of their team's work is still valuable.

## Generic Module Strategy

The application is designed to be generic and can be extended to support other types of evaluation categories (e.g., bug-fix counts, on-time deliveries). To add a new evaluation category, you need to:

1.  Add a new `EvaluationCategory` to the database.
2.  Add a new `CareerTrackCategoryWeight` to define the weight of the new category for each career track.
3.  When creating a `PerformanceReview`, add a `PerformanceReviewItem` with the new category and the score.

The `PerformanceService` will then automatically include the new category in the calculation of the average score.

## Scaling Strategy

To support a large number of users (e.g., 200k+ employees), the following strategies can be implemented:

-   **Database Optimization:**
    -   **Indexing:** All foreign keys and columns that are frequently used in `WHERE` clauses should have indexes to speed up query execution.
    -   **Connection Pooling:** The application uses the default connection pooling provided by ADO.NET, which is enabled by default in ASP.NET Core.
    -   **Read Replicas:** For read-heavy workloads, a read replica of the database can be created to offload read queries from the primary database. This can be implemented using the database provider's features (e.g., SQL Server Always On Availability Groups).
-   **Caching:**
    -   **Distributed Cache:** A distributed cache like Redis can be used to cache frequently accessed data, such as employee data, performance reviews, and job levels. This will reduce the load on the database and improve the performance of the application.
    -   **Cache-Aside Pattern:** The application can implement the cache-aside pattern to load data from the cache first, and if the data is not found in the cache, it will be loaded from the database and stored in the cache for future requests.
-   **Asynchronous Processing:**
    -   **Message Queues:** For long-running tasks, such as generating reports or sending notifications, a message queue like RabbitMQ can be used to process these tasks in the background. This will prevent the application from being blocked by long-running tasks and improve the responsiveness of the API.
-   **Horizontal Scaling:**
    -   **Load Balancing:** The application can be deployed to multiple servers and a load balancer can be used to distribute the traffic between them. This will improve the availability and scalability of the application.
    -   **Stateless API:** The API is stateless, which means that each request is independent and does not rely on any state stored on the server. This makes it easy to scale the application horizontally by adding more servers.

## Project Structure

```
.
├── App
│   ├── Controllers
│   ├── Data
│   ├── Helpers
│   ├── Migrations
│   ├── Models
│   ├── Properties
│   ├── Services
│   ├── wwwroot
│   ├── EPAPI.csproj
│   └── ...
├── IntegrationTests
│   ├── EPAPI.IntegrationTests.csproj
│   └── ...
└── UnitTests
    ├── EPAPI.Tests.csproj
    └── ...
```