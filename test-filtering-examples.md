# xUnit Trait Filtering Examples

This document demonstrates various ways to filter and run tests using xUnit traits.

## Basic Trait Filtering

### Run tests by Category
```bash
# Run only Unit tests
dotnet test --filter "Category=Unit"

# Run only Integration tests
dotnet test --filter "Category=Integration"

# Run Unit OR Integration tests
dotnet test --filter "Category=Unit|Category=Integration"
```

### Run tests by Priority
```bash
# Run only High priority tests
dotnet test --filter "Priority=High"

# Run Critical priority tests
dotnet test --filter "Priority=Critical"

# Run High OR Critical priority tests
dotnet test --filter "Priority=High|Priority=Critical"
```

### Run tests by Feature
```bash
# Run only UserManagement feature tests
dotnet test --filter "Feature=UserManagement"

# Run Division feature tests
dotnet test --filter "Feature=Division"

# Run FileOperations feature tests
dotnet test --filter "Feature=FileOperations"
```

## Advanced Trait Filtering

### Combine multiple traits (AND logic)
```bash
# Run Unit tests with High priority
dotnet test --filter "Category=Unit&Priority=High"

# Run Integration tests for FileOperations
dotnet test --filter "Category=Integration&Feature=FileOperations"

# Run High priority UserManagement tests
dotnet test --filter "Priority=High&Feature=UserManagement"
```

### Complex filtering with parentheses
```bash
# Run Unit tests with High OR Critical priority
dotnet test --filter "Category=Unit&(Priority=High|Priority=Critical)"

# Run High priority tests that are either Unit or Integration
dotnet test --filter "Priority=High&(Category=Unit|Category=Integration)"

# Run Exception tests with High or Critical priority
dotnet test --filter "Type=Exception&(Priority=High|Priority=Critical)"
```

### Exclude tests using NOT logic
```bash
# Run all tests except Integration tests
dotnet test --filter "Category!=Integration"

# Run all tests except Low priority
dotnet test --filter "Priority!=Low"

# Run all tests except Slow tests
dotnet test --filter "Type!=Slow"
```

## Custom Trait Filtering

### Filter by custom attributes
```bash
# Run tests owned by specific team member
dotnet test --filter "Owner=john.doe"

# Run database tests for SqlServer
dotnet test --filter "DatabaseType=SqlServer"

# Run tests that require specific environment
dotnet test --filter "Environment=Development"

# Run bug fix tests
dotnet test --filter "BugNumber=12345"
```

### Performance and specialized tests
```bash
# Run performance tests
dotnet test --filter "Category=Performance"

# Run tests with performance timeout under 1000ms
dotnet test --filter "TimeoutMs=1000"

# Run CI-specific tests
dotnet test --filter "Category=CI"

# Run Security tests
dotnet test --filter "Category=Security"
```

## Practical Test Execution Scenarios

### Development Workflow
```bash
# Run fast Unit tests during development
dotnet test --filter "Category=Unit&Type!=Slow"

# Run all tests for a specific feature before commit
dotnet test --filter "Feature=UserManagement"

# Run critical tests before deployment
dotnet test --filter "Priority=Critical"
```

### CI/CD Pipeline Examples
```bash
# Stage 1: Fast feedback - Unit tests only
dotnet test --filter "Category=Unit" --logger "trx;LogFileName=unit-tests.xml"

# Stage 2: Integration tests
dotnet test --filter "Category=Integration" --logger "trx;LogFileName=integration-tests.xml"

# Stage 3: Performance tests
dotnet test --filter "Category=Performance" --logger "trx;LogFileName=performance-tests.xml"

# Final stage: All critical tests
dotnet test --filter "Priority=Critical" --logger "trx;LogFileName=critical-tests.xml"
```

### Environment-Specific Testing
```bash
# Development environment tests
dotnet test --filter "Environment=Development|Category=Unit"

# Staging environment tests
dotnet test --filter "Environment=Staging"

# CI environment tests
dotnet test --filter "Environment=CI"
```

### Team-Based Test Execution
```bash
# Run tests owned by database team
dotnet test --filter "Owner=database.team"

# Run tests owned by security team
dotnet test --filter "Owner=security.team"

# Run tests owned by specific developer
dotnet test --filter "Owner=jane.smith"
```

## Visual Studio Test Explorer

In Visual Studio, you can also filter tests using the Test Explorer:

1. Open Test Explorer (Test → Test Explorer)
2. Use the search box to filter by trait values:
   - Type `Category:Unit` to show only unit tests
   - Type `Priority:High` to show only high priority tests
   - Type `Feature:UserManagement` to show feature-specific tests

## Test Categories by Usage

### Smoke Tests (Critical Path)
```bash
dotnet test --filter "Priority=Critical"
```

### Regression Tests (Bug Fixes)
```bash
dotnet test --filter "Category=BugFix"
```

### Feature-Specific Testing
```bash
dotnet test --filter "Feature=UserManagement&Category=Unit"
dotnet test --filter "Feature=FileOperations&Category=Integration"
```

### Database Testing
```bash
dotnet test --filter "DatabaseType=SqlServer&Environment=Development"
dotnet test --filter "DatabaseType=PostgreSQL&Environment=Integration"
```

This trait-based approach allows for flexible test execution strategies that can adapt to different development workflows, CI/CD pipelines, and team responsibilities.