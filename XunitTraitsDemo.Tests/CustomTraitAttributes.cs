using Xunit.Sdk;

namespace XunitTraitsDemo.Tests;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class BugTraitAttribute : Attribute, ITraitAttribute
{
    public BugTraitAttribute(int bugNumber)
    {
        BugNumber = bugNumber;
    }

    public int BugNumber { get; }
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class OwnerTraitAttribute : Attribute, ITraitAttribute
{
    public OwnerTraitAttribute(string owner)
    {
        Owner = owner ?? throw new ArgumentNullException(nameof(owner));
    }

    public string Owner { get; }
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class PerformanceTestAttribute : Attribute, ITraitAttribute
{
    public PerformanceTestAttribute(int timeoutMs = 5000)
    {
        TimeoutMs = timeoutMs;
    }

    public int TimeoutMs { get; }
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class DatabaseTestAttribute : Attribute, ITraitAttribute
{
    public DatabaseTestAttribute(string databaseType = "SqlServer")
    {
        DatabaseType = databaseType;
    }

    public string DatabaseType { get; }
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class RequiresEnvironmentAttribute : Attribute, ITraitAttribute
{
    public RequiresEnvironmentAttribute(string environment)
    {
        Environment = environment ?? throw new ArgumentNullException(nameof(environment));
    }

    public string Environment { get; }
}