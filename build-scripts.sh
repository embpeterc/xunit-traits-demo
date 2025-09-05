#!/bin/bash

# Bash Build Scripts for xUnit Traits Demo

echo "xUnit Traits Demo - Build and Test Scripts"
echo "======================================="

# Function to run all tests
run_all_tests() {
    echo "Running all tests..."
    dotnet test --verbosity normal
}

# Function to run unit tests only
run_unit_tests() {
    echo "Running Unit tests only..."
    dotnet test --filter "Category=Unit" --verbosity normal
}

# Function to run integration tests only
run_integration_tests() {
    echo "Running Integration tests only..."
    dotnet test --filter "Category=Integration" --verbosity normal
}

# Function to run critical tests
run_critical_tests() {
    echo "Running Critical priority tests..."
    dotnet test --filter "Priority=Critical" --verbosity normal
}

# Function to run high priority tests
run_high_priority_tests() {
    echo "Running High priority tests..."
    dotnet test --filter "Priority=High" --verbosity normal
}

# Function to run feature-specific tests
run_feature_tests() {
    if [ -z "$1" ]; then
        echo "Usage: run_feature_tests <feature_name>"
        echo "Example: run_feature_tests UserManagement"
        return 1
    fi
    echo "Running tests for feature: $1..."
    dotnet test --filter "Feature=$1" --verbosity normal
}

# Function to run owner-specific tests
run_owner_tests() {
    if [ -z "$1" ]; then
        echo "Usage: run_owner_tests <owner_name>"
        echo "Example: run_owner_tests john.doe"
        return 1
    fi
    echo "Running tests owned by: $1..."
    dotnet test --filter "Owner=$1" --verbosity normal
}

# Function to run exception tests
run_exception_tests() {
    echo "Running Exception handling tests..."
    dotnet test --filter "Type=Exception" --verbosity normal
}

# Function to run performance tests
run_performance_tests() {
    echo "Running Performance tests..."
    dotnet test --filter "Category=Performance" --verbosity normal
}

# Function to show test summary
show_test_summary() {
    echo "Test Summary by Categories:"
    echo "=========================="
    
    echo "Unit Tests:"
    dotnet test --filter "Category=Unit" --verbosity quiet | grep -E "(Passed|Failed|Skipped)"
    
    echo "Integration Tests:"
    dotnet test --filter "Category=Integration" --verbosity quiet | grep -E "(Passed|Failed|Skipped)"
    
    echo "Critical Tests:"
    dotnet test --filter "Priority=Critical" --verbosity quiet | grep -E "(Passed|Failed|Skipped)"
}

# Function to show menu
show_menu() {
    echo ""
    echo "Available Commands:"
    echo "=================="
    echo "run_all_tests                    - Run all tests"
    echo "run_unit_tests                   - Run unit tests only"
    echo "run_integration_tests            - Run integration tests only"
    echo "run_critical_tests               - Run critical priority tests"
    echo "run_high_priority_tests          - Run high priority tests"
    echo "run_exception_tests              - Run exception handling tests"
    echo "run_performance_tests            - Run performance tests"
    echo "run_feature_tests <feature>      - Run tests for specific feature"
    echo "run_owner_tests <owner>          - Run tests owned by specific person"
    echo "show_test_summary                - Show summary of test results"
    echo ""
    echo "Examples:"
    echo "run_feature_tests UserManagement"
    echo "run_feature_tests FileOperations"
    echo "run_owner_tests john.doe"
    echo "run_owner_tests jane.smith"
}

# CI/CD Pipeline simulation
run_ci_pipeline() {
    echo "Running CI/CD Pipeline Simulation..."
    echo "===================================="
    
    echo "Stage 1: Fast Unit Tests"
    dotnet test --filter "Category=Unit&Type!=Slow" --logger "console;verbosity=minimal"
    
    echo "Stage 2: Integration Tests"
    dotnet test --filter "Category=Integration" --logger "console;verbosity=minimal"
    
    echo "Stage 3: Critical Tests"
    dotnet test --filter "Priority=Critical" --logger "console;verbosity=minimal"
    
    echo "Pipeline Complete!"
}

# Make functions available when script is sourced
if [ "$1" = "menu" ]; then
    show_menu
elif [ "$1" = "pipeline" ]; then
    run_ci_pipeline
elif [ "$1" = "all" ]; then
    run_all_tests
elif [ "$1" = "unit" ]; then
    run_unit_tests
elif [ "$1" = "integration" ]; then
    run_integration_tests
elif [ "$1" = "critical" ]; then
    run_critical_tests
elif [ "$1" = "summary" ]; then
    show_test_summary
else
    show_menu
fi