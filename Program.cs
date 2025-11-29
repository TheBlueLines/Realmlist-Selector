namespace Realmlist_Selector
{
	internal static class Program
	{
		[STAThread]
		static void Main()
		{
			ApplicationConfiguration.Initialize();
			Application.SetColorMode(SystemColorMode.System);
			Application.Run(new Base());
		}
	}
}