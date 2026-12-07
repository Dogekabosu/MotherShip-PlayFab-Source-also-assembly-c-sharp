using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace PlayFab.Internal
{
	// Token: 0x020001C8 RID: 456
	public static class PlayFabUtil
	{
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0001E8E8 File Offset: 0x0001CAE8
		public static string timeStamp
		{
			get
			{
				return DateTime.Now.ToString(PlayFabUtil._defaultDateTimeFormats[9]);
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x0001E90C File Offset: 0x0001CB0C
		public static string utcTimeStamp
		{
			get
			{
				return DateTime.UtcNow.ToString(PlayFabUtil._defaultDateTimeFormats[2]);
			}
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0001E92D File Offset: 0x0001CB2D
		public static string Format(string text, params object[] args)
		{
			if (args.Length == 0)
			{
				return text;
			}
			return string.Format(text, args);
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0001E93C File Offset: 0x0001CB3C
		public static string ReadAllFileText(string filename)
		{
			if (!File.Exists(filename))
			{
				return string.Empty;
			}
			if (PlayFabUtil._sb == null)
			{
				PlayFabUtil._sb = new StringBuilder();
			}
			PlayFabUtil._sb.Length = 0;
			using (FileStream fileStream = new FileStream(filename, FileMode.Open))
			{
				using (BinaryReader binaryReader = new BinaryReader(fileStream))
				{
					while (binaryReader.BaseStream.Position != binaryReader.BaseStream.Length)
					{
						PlayFabUtil._sb.Append(binaryReader.ReadChar());
					}
				}
			}
			return PlayFabUtil._sb.ToString();
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0001E9EC File Offset: 0x0001CBEC
		public static T TryEnumParse<T>(string value, T defaultValue)
		{
			T result;
			try
			{
				result = (T)((object)Enum.Parse(typeof(T), value));
			}
			catch (InvalidCastException)
			{
				result = defaultValue;
			}
			catch (Exception ex)
			{
				Debug.LogError("Enum cast failed with unknown error: " + ex.Message);
				result = defaultValue;
			}
			return result;
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0001EA50 File Offset: 0x0001CC50
		internal static string GetLocalSettingsFileProperty(string propertyKey)
		{
			string text = null;
			string text2 = Path.Combine(Directory.GetCurrentDirectory(), PlayFabUtil._localSettingsFileName);
			if (File.Exists(text2))
			{
				text = PlayFabUtil.ReadAllFileText(text2);
			}
			else
			{
				string text3 = Path.Combine(Path.GetTempPath(), PlayFabUtil._localSettingsFileName);
				if (File.Exists(text3))
				{
					text = PlayFabUtil.ReadAllFileText(text3);
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				Dictionary<string, object> dictionary = PluginManager.GetPlugin<ISerializerPlugin>(PluginContract.PlayFab_Serializer, "").DeserializeObject<Dictionary<string, object>>(text);
				try
				{
					object obj;
					if (dictionary.TryGetValue(propertyKey, out obj))
					{
						return (obj == null) ? null : obj.ToString();
					}
					return null;
				}
				catch (KeyNotFoundException)
				{
					return string.Empty;
				}
			}
			return string.Empty;
		}

		// Token: 0x040009FC RID: 2556
		private static string _localSettingsFileName = "playfab.local.settings.json";

		// Token: 0x040009FD RID: 2557
		public static readonly string[] _defaultDateTimeFormats = new string[]
		{
			"yyyy-MM-ddTHH:mm:ss.FFFFFFZ",
			"yyyy-MM-ddTHH:mm:ss.FFFFZ",
			"yyyy-MM-ddTHH:mm:ss.FFFZ",
			"yyyy-MM-ddTHH:mm:ss.FFZ",
			"yyyy-MM-ddTHH:mm:ssZ",
			"yyyy-MM-dd HH:mm:ssZ",
			"yyyy-MM-dd HH:mm:ss.FFFFFF",
			"yyyy-MM-dd HH:mm:ss.FFFF",
			"yyyy-MM-dd HH:mm:ss.FFF",
			"yyyy-MM-dd HH:mm:ss.FF",
			"yyyy-MM-dd HH:mm:ss",
			"yyyy-MM-dd HH:mm.ss.FFFF",
			"yyyy-MM-dd HH:mm.ss.FFF",
			"yyyy-MM-dd HH:mm.ss.FF",
			"yyyy-MM-dd HH:mm.ss"
		};

		// Token: 0x040009FE RID: 2558
		public const int DEFAULT_UTC_OUTPUT_INDEX = 2;

		// Token: 0x040009FF RID: 2559
		public const int DEFAULT_LOCAL_OUTPUT_INDEX = 9;

		// Token: 0x04000A00 RID: 2560
		public static DateTimeStyles DateTimeStyles = DateTimeStyles.RoundtripKind;

		// Token: 0x04000A01 RID: 2561
		[ThreadStatic]
		private static StringBuilder _sb;
	}
}
