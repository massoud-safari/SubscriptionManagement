# Subscription Management System

A subscription management system built with .NET 8 following Clean Architecture principles.

## Architecture & Technology Choices

### Why This Structure?

**Clean Architecture Implementation:**
- **Domain Layer**: Contains business entities and contracts, ensuring business logic independence
- **Application Layer**: Implements use cases with CQRS pattern (Commands/Queries) for clear separation of concerns
- **Infrastructure Layer**: Handles data access and external dependencies with Entity Framework Core
- **API Layer**: Provides REST endpoints with JWT authentication
- **Blazor Server App**: Interactive web UI with server-side rendering and real-time updates

**Technology Stack:**
- **.NET 8**: Latest LTS version with improved performance and features
- **Entity Framework Core**: Mature ORM with excellent tooling and performance
- **SQL Server**: Reliable, scalable database with strong consistency
- **JWT Authentication**: Stateless, scalable authentication mechanism
- **Blazor Server**: Interactive web UI with SignalR for real-time communication
- **Bootstrap 5**: Responsive UI framework with modern design
- **AWS Cognito**: Cloud-based authentication and user management (production-ready)
- **xUnit + Moq**: Industry-standard testing framework with mocking capabilities

**Benefits:**
- **Testability**: Each layer can be tested independently
- **Maintainability**: Clear separation of concerns and dependencies
- **Scalability**: Loose coupling allows for easy modifications and extensions
- **SOLID Principles**: Dependency inversion and single responsibility throughout

## Blazor Server Application

### Features:
- **Authentication System**: Login/logout with demo credentials and AWS Cognito integration
- **Subscription Management**: View available plans, activate subscriptions, and deactivate current subscriptions
- **Real-time UI**: Server-side rendering with SignalR for responsive user experience
- **Responsive Design**: Bootstrap-based UI that works on desktop and mobile devices
- **Authorization**: Route-based security ensuring only authenticated users access protected features

### Demo Credentials:
- **Email**: demo@example.com
- **Password**: Demo123!

### Pages:
- **Login** (`/login`): User authentication with form validation
- **Subscriptions** (`/subscriptions`): Main dashboard showing available plans and user subscriptions
- **Logout** (`/logout`): Session cleanup and redirect

### AWS Integration:
- **Production-ready** AWS Cognito configuration for user management
- **Infrastructure documentation** for complete AWS deployment
- **Security best practices** with proper IAM roles and policies

## Large-Scale Production Considerations

### Infrastructure Changes:
- **Microservices Architecture**: Split into separate services (User Management, Subscription Plans, Billing)
- **Message Queues**: Implement RabbitMQ/Azure Service Bus for async communication
- **Caching**: Add Redis for frequently accessed data (subscription plans, user sessions)
- **Load Balancing**: Multiple API instances behind load balancer
- **Database**: Read replicas, connection pooling, and database sharding

### Security Enhancements:
- **OAuth 2.0/OpenID Connect**: Replace simple JWT with proper identity provider
- **API Gateway**: Centralized authentication, rate limiting, and routing
- **Secrets Management**: Azure Key Vault or AWS Secrets Manager
- **HTTPS Everywhere**: TLS termination at load balancer level

### Monitoring & Observability:
- **Logging**: Structured logging with Serilog and centralized log aggregation
- **Metrics**: Application Performance Monitoring (APM) tools
- **Health Checks**: Comprehensive health endpoints for all dependencies
- **Distributed Tracing**: Track requests across multiple services

### Performance Optimizations:
- **CQRS with Event Sourcing**: Separate read/write models for better performance
- **Background Jobs**: Hangfire or Azure Functions for async processing
- **CDN**: Static content delivery optimization
- **Database Optimization**: Proper indexing, query optimization, and partitioning

## Development Time

**Total Time Invested: ~6-7 hours**

**Breakdown:**
- Project setup and Clean Architecture structure: 45 minutes
- Domain entities and business logic: 30 minutes
- Application layer (handlers, DTOs): 45 minutes
- Infrastructure layer (repositories, DbContext): 30 minutes
- REST API controllers and JWT setup: 45 minutes
- Blazor Server app with authentication: 90 minutes
- AWS infrastructure documentation: 45 minutes
- Comprehensive testing suite: 90 minutes
- Documentation and final touches: 45 minutes

## AI Assistance Usage

### Areas Where AI Was Utilized:

**Code Generation (70% AI-assisted):**
- **Boilerplate Code**: Entity classes, DTOs, and repository interfaces
- **Test Cases**: Unit test structure and test data setup
- **Configuration**: JWT setup and Entity Framework configuration
- **Blazor Components**: Razor pages, authentication state management, and UI components
- **AWS Infrastructure**: CloudFormation templates and deployment scripts

**Code Review & Optimization (50% AI-assisted):**
- **Best Practices**: Ensuring SOLID principles and Clean Architecture compliance
- **Error Handling**: Proper exception handling and validation patterns
- **Performance**: Query optimization suggestions and async/await patterns

**Documentation (80% AI-assisted):**
- **Code Comments**: XML documentation for public APIs
- **README Structure**: This documentation outline and technical explanations

### Human-Driven Decisions:
- **Architecture Design**: Overall system structure and layer responsibilities
- **Business Logic**: Domain rules and validation logic
- **Technology Choices**: Framework and library selections
- **Testing Strategy**: Test coverage decisions and integration test scenarios

### AI Tools Used:
- **Code Completion**: IntelliSense-style suggestions for repetitive patterns
- **Code Generation**: Template-based class and method generation
- **Documentation**: Technical writing assistance and formatting

The AI assistance significantly accelerated development while maintaining code quality and architectural integrity. Human oversight ensured business requirements alignment and architectural decisions remained sound.

## Project Structure

```
SubscriptionManagement/
├── SubscriptionManagement.Domain/          # Business entities and contracts
├── SubscriptionManagement.Application/     # Use cases and business logic
├── SubscriptionManagement.Infrastructure/  # Data access and external services
├── SubscriptionManagement.RestApi/         # REST API endpoints
├── SubscriptionManagement.BlazorApp/       # Interactive web application
├── SubscriptionManagement.Tests/          # Unit and integration tests
├── AWS-Infrastructure.md                  # AWS deployment guide
└── README.md                             # Project documentation
```

## Getting Started

### Prerequisites:
- .NET 8 SDK
- SQL Server LocalDB
- Visual Studio 2022 or JetBrains Rider

### Running the Application:
1. **Clone the repository**
2. **Build the solution**: `dotnet build`
3. **Run tests**: `dotnet test`
4. **Start REST API**: `dotnet run --project SubscriptionManagement.RestApi`
5. **Start Blazor App**: `dotnet run --project SubscriptionManagement.BlazorApp`
6. **Access the application**: Navigate to `https://localhost:5001`

### Demo Credentials:
- **Email**: demo@example.com
- **Password**: Demo123!
