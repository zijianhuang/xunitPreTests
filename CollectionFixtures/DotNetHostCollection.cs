using Xunit;

namespace CollectionFixtures;

public class TestConstants
{
	public const string LaunchServicesAndInit = "LaunchWebApi";
}

[CollectionDefinition(TestConstants.LaunchServicesAndInit)]
public class DotNetHostCollection : ICollectionFixture<ServicesFixture>
{
	// This class has no code, and is never created. Its purpose is simply
	// to be the place to apply [CollectionDefinition] and all the
	// ICollectionFixture<> interfaces.
}

public class ServicesFixture : IDisposable
{
	public ServicesFixture()
	{
		// Initialize your services here
		Console.WriteLine("ServicesFixture initialized");
	}
	public void Dispose()
	{
		// Clean up your services here
		Console.WriteLine("ServicesFixture disposed");
	}
}