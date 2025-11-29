using System.Text.Json;

namespace TTMC.Realmlist
{
	public class API
	{
		private HttpClient client = new();
		public Dictionary<string, Realm> GetRealms(string url = "http://nzx.hu/realmlist.json")
		{
			string json = client.GetStringAsync(url).Result;
			Dictionary<string, Realm>? dictionary = JsonSerializer.Deserialize<Dictionary<string, Realm>>(json);
			if (dictionary == null)
			{
				throw new("Invalid json");
			}
			return dictionary;
		}
	}
	public class Realm
	{
		public string? realmlist { get; set; }
		public string? portal { get; set; }
	}
}