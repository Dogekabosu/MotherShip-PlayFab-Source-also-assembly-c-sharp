using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200019D RID: 413
	[Serializable]
	public class FunctionExecutionError : PlayFabBaseModel
	{
		// Token: 0x04000938 RID: 2360
		public string Error;

		// Token: 0x04000939 RID: 2361
		public string Message;

		// Token: 0x0400093A RID: 2362
		public string StackTrace;
	}
}
