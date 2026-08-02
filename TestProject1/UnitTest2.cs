using CollectionFixtures;

namespace TestProject1
{
	[Collection(TestConstants.LaunchServicesAndInit)]
	public class UnitTest2
	{
		private readonly ITestOutputHelper output;
		public UnitTest2(ITestOutputHelper output)
		{
			this.output = output;
		}
		[Fact]
		public void Test1()
		{
			Console.WriteLine("Test1 is running");
			Thread.Sleep(3000);
			Console.WriteLine("Test1 is completed");
		}

		[Fact]
		public void Test2()
		{
			output.WriteLine("Test2 is running");
			Thread.Sleep(5000);
			output.WriteLine("Test2 is completed");
		}
	}
}
