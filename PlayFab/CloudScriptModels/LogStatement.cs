using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001A7 RID: 423
	[Serializable]
	public class LogStatement : PlayFabBaseModel
	{
		// Token: 0x04000962 RID: 2402
		public object Data;

		// Token: 0x04000963 RID: 2403
		public string Level;

		// Token: 0x04000964 RID: 2404
		public string Message;
	}
}
