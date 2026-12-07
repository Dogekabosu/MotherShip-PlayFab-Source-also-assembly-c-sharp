using System;
using System.Collections.Generic;
using System.Text;
using PlayFab.Internal;
using UnityEngine;

namespace PlayFab
{
	// Token: 0x02000045 RID: 69
	public static class PlayFabSettings
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00019152 File Offset: 0x00017352
		private static PlayFabSharedSettings PlayFabSharedPrivate
		{
			get
			{
				if (PlayFabSettings._playFabShared == null)
				{
					PlayFabSettings._playFabShared = PlayFabSettings.GetSharedSettingsObjectPrivate();
				}
				return PlayFabSettings._playFabShared;
			}
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00019170 File Offset: 0x00017370
		private static PlayFabSharedSettings GetSharedSettingsObjectPrivate()
		{
			PlayFabSharedSettings[] array = Resources.LoadAll<PlayFabSharedSettings>("PlayFabSharedSettings");
			if (array.Length != 1)
			{
				Debug.LogWarning("The number of PlayFabSharedSettings objects should be 1: " + array.Length.ToString());
				Debug.LogWarning("If you are upgrading your SDK, you can ignore this warning as PlayFabSharedSettings will be imported soon. If you are not upgrading your SDK and you see this message, you should re-download the latest PlayFab source code.");
			}
			return array[0];
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x000191B5 File Offset: 0x000173B5
		public static string DeviceUniqueIdentifier
		{
			get
			{
				return SystemInfo.deviceUniqueIdentifier;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x000191BC File Offset: 0x000173BC
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x000191C8 File Offset: 0x000173C8
		public static string TitleId
		{
			get
			{
				return PlayFabSettings.staticSettings.TitleId;
			}
			set
			{
				PlayFabSettings.staticSettings.TitleId = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x000191D5 File Offset: 0x000173D5
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x000191E1 File Offset: 0x000173E1
		internal static string VerticalName
		{
			get
			{
				return PlayFabSettings.staticSettings.VerticalName;
			}
			set
			{
				PlayFabSettings.staticSettings.VerticalName = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x000191EE File Offset: 0x000173EE
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x000191FA File Offset: 0x000173FA
		public static bool DisableAdvertising
		{
			get
			{
				return PlayFabSettings.staticSettings.DisableAdvertising;
			}
			set
			{
				PlayFabSettings.staticSettings.DisableAdvertising = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x00019207 File Offset: 0x00017407
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x00019213 File Offset: 0x00017413
		public static bool DisableDeviceInfo
		{
			get
			{
				return PlayFabSettings.staticSettings.DisableDeviceInfo;
			}
			set
			{
				PlayFabSettings.staticSettings.DisableDeviceInfo = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x00019220 File Offset: 0x00017420
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x0001922C File Offset: 0x0001742C
		public static bool DisableFocusTimeCollection
		{
			get
			{
				return PlayFabSettings.staticSettings.DisableFocusTimeCollection;
			}
			set
			{
				PlayFabSettings.staticSettings.DisableFocusTimeCollection = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00019239 File Offset: 0x00017439
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x00019245 File Offset: 0x00017445
		[Obsolete("LogLevel has been deprecated, please use UnityEngine.Debug.Log for your logging needs.")]
		public static PlayFabLogLevel LogLevel
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.LogLevel;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.LogLevel = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x00019252 File Offset: 0x00017452
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x0001925E File Offset: 0x0001745E
		public static WebRequestType RequestType
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.RequestType;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.RequestType = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x0001926B File Offset: 0x0001746B
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x00019277 File Offset: 0x00017477
		public static int RequestTimeout
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.RequestTimeout;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.RequestTimeout = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x00019284 File Offset: 0x00017484
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x00019290 File Offset: 0x00017490
		public static bool RequestKeepAlive
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.RequestKeepAlive;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.RequestKeepAlive = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0001929D File Offset: 0x0001749D
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x000192A9 File Offset: 0x000174A9
		public static bool CompressApiData
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.CompressApiData;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.CompressApiData = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x000192B6 File Offset: 0x000174B6
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x000192C2 File Offset: 0x000174C2
		public static string LoggerHost
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.LoggerHost;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.LoggerHost = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x000192CF File Offset: 0x000174CF
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x000192DB File Offset: 0x000174DB
		public static int LoggerPort
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.LoggerPort;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.LoggerPort = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x000192E8 File Offset: 0x000174E8
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x000192F4 File Offset: 0x000174F4
		public static bool EnableRealTimeLogging
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.EnableRealTimeLogging;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.EnableRealTimeLogging = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x00019301 File Offset: 0x00017501
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x0001930D File Offset: 0x0001750D
		public static int LogCapLimit
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.LogCapLimit;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.LogCapLimit = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x0001931A File Offset: 0x0001751A
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x0001932F File Offset: 0x0001752F
		public static string LocalApiServer
		{
			get
			{
				return PlayFabSettings._localApiServer ?? PlayFabUtil.GetLocalSettingsFileProperty("LocalApiServer");
			}
			set
			{
				PlayFabSettings._localApiServer = value;
			}
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00019338 File Offset: 0x00017538
		public static string GetFullUrl(string apiCall, Dictionary<string, string> getParams, PlayFabApiSettings apiSettings = null)
		{
			StringBuilder stringBuilder = new StringBuilder(1000);
			string text = null;
			string text2 = null;
			string text3 = null;
			if (apiSettings != null)
			{
				if (!string.IsNullOrEmpty(apiSettings.ProductionEnvironmentUrl))
				{
					text = apiSettings.ProductionEnvironmentUrl;
				}
				if (!string.IsNullOrEmpty(apiSettings.VerticalName))
				{
					text2 = apiSettings.VerticalName;
				}
				if (!string.IsNullOrEmpty(apiSettings.TitleId))
				{
					text3 = apiSettings.TitleId;
				}
			}
			if (text == null)
			{
				text = ((!string.IsNullOrEmpty(PlayFabSettings.PlayFabSharedPrivate.ProductionEnvironmentUrl)) ? PlayFabSettings.PlayFabSharedPrivate.ProductionEnvironmentUrl : "playfabapi.com");
			}
			if (text2 == null && apiSettings != null && !string.IsNullOrEmpty(apiSettings.VerticalName))
			{
				text2 = apiSettings.VerticalName;
			}
			if (text3 == null)
			{
				text3 = PlayFabSettings.PlayFabSharedPrivate.TitleId;
			}
			string text4 = text;
			if (!text4.StartsWith("http"))
			{
				stringBuilder.Append("https://");
				if (!string.IsNullOrEmpty(text3))
				{
					stringBuilder.Append(text3).Append(".");
				}
				if (!string.IsNullOrEmpty(text2))
				{
					stringBuilder.Append(text2).Append(".");
				}
			}
			stringBuilder.Append(text4).Append(apiCall);
			if (getParams != null)
			{
				bool flag = true;
				foreach (KeyValuePair<string, string> keyValuePair in getParams)
				{
					if (flag)
					{
						stringBuilder.Append("?");
						flag = false;
					}
					else
					{
						stringBuilder.Append("&");
					}
					stringBuilder.Append(keyValuePair.Key).Append("=").Append(keyValuePair.Value);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400040C RID: 1036
		private static PlayFabSharedSettings _playFabShared = null;

		// Token: 0x0400040D RID: 1037
		public static readonly PlayFabApiSettings staticSettings = new PlayFabSettingsRedirect(() => PlayFabSettings.PlayFabSharedPrivate);

		// Token: 0x0400040E RID: 1038
		public static PlayFabAuthenticationContext staticPlayer = new PlayFabAuthenticationContext();

		// Token: 0x0400040F RID: 1039
		public const string SdkVersion = "2.87.200602";

		// Token: 0x04000410 RID: 1040
		public const string BuildIdentifier = "jbuild_unitysdk__sdk-unity-3-slave_0";

		// Token: 0x04000411 RID: 1041
		public const string VersionString = "UnitySDK-2.87.200602";

		// Token: 0x04000412 RID: 1042
		public const string AD_TYPE_IDFA = "Idfa";

		// Token: 0x04000413 RID: 1043
		public const string AD_TYPE_ANDROID_ID = "Adid";

		// Token: 0x04000414 RID: 1044
		public const string DefaultPlayFabApiUrl = "playfabapi.com";

		// Token: 0x04000415 RID: 1045
		private static string _localApiServer;
	}
}
