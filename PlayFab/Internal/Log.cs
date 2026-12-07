using System;
using UnityEngine;

namespace PlayFab.Internal
{
	// Token: 0x020001BE RID: 446
	[Obsolete("This logging utility has been deprecated. Use UnityEngine.Debug.Log")]
	public static class Log
	{
		// Token: 0x06000633 RID: 1587 RVA: 0x0001CC34 File Offset: 0x0001AE34
		[Obsolete("Debug is deprecated.")]
		public static void Debug(string text, params object[] args)
		{
			if ((PlayFabSettings.LogLevel & PlayFabLogLevel.Debug) != PlayFabLogLevel.None)
			{
				UnityEngine.Debug.Log(PlayFabUtil.timeStamp + " DEBUG: " + PlayFabUtil.Format(text, args));
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0001CC5A File Offset: 0x0001AE5A
		[Obsolete("Info is deprecated.")]
		public static void Info(string text, params object[] args)
		{
			if ((PlayFabSettings.LogLevel & PlayFabLogLevel.Info) != PlayFabLogLevel.None)
			{
				UnityEngine.Debug.Log(PlayFabUtil.timeStamp + " INFO: " + PlayFabUtil.Format(text, args));
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001CC80 File Offset: 0x0001AE80
		[Obsolete("Warning is deprecated.")]
		public static void Warning(string text, params object[] args)
		{
			if ((PlayFabSettings.LogLevel & PlayFabLogLevel.Warning) != PlayFabLogLevel.None)
			{
				UnityEngine.Debug.LogWarning(PlayFabUtil.timeStamp + " WARNING: " + PlayFabUtil.Format(text, args));
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001CCA6 File Offset: 0x0001AEA6
		[Obsolete("Error is deprecated.")]
		public static void Error(string text, params object[] args)
		{
			if ((PlayFabSettings.LogLevel & PlayFabLogLevel.Error) != PlayFabLogLevel.None)
			{
				UnityEngine.Debug.LogError(PlayFabUtil.timeStamp + " ERROR: " + PlayFabUtil.Format(text, args));
			}
		}
	}
}
