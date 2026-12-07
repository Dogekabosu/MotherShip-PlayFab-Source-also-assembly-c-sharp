using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001B5 RID: 437
	[Serializable]
	public class ScriptExecutionError : PlayFabBaseModel
	{
		// Token: 0x0400099E RID: 2462
		public string Error;

		// Token: 0x0400099F RID: 2463
		public string Message;

		// Token: 0x040009A0 RID: 2464
		public string StackTrace;
	}
}
