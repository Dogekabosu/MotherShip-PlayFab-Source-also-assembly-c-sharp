using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002DD RID: 733
	[Serializable]
	public class ScriptExecutionError : PlayFabBaseModel
	{
		// Token: 0x04000EEB RID: 3819
		public string Error;

		// Token: 0x04000EEC RID: 3820
		public string Message;

		// Token: 0x04000EED RID: 3821
		public string StackTrace;
	}
}
