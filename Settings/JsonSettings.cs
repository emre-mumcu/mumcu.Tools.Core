namespace mumcu.Tools.Core.Settings;

public static class JsonSettings
{
	// Newtonsoft.Json
	// dotnet add package Newtonsoft.Json
	public static Newtonsoft.Json.JsonSerializerSettings NewtonsoftJsonSerializerSettings
	{
		get
		{
			return new Newtonsoft.Json.JsonSerializerSettings()
			{
				Formatting = Newtonsoft.Json.Formatting.None,
				PreserveReferencesHandling = Newtonsoft.Json.PreserveReferencesHandling.None,
				ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore,
				NullValueHandling = Newtonsoft.Json.NullValueHandling.Include,
				Culture = new System.Globalization.CultureInfo("tr-TR")
			};
		}
	}

	// System.Text.Json
	public static System.Text.Json.JsonSerializerOptions SystemTextJsonSerializerOptions
	{
		get
		{
			return new System.Text.Json.JsonSerializerOptions
			{
				WriteIndented = false,
				DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never,
				ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
				Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
			};
		}
	}
}
