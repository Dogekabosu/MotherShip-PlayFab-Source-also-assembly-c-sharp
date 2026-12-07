using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001B4 RID: 436
	[Serializable]
	public class RegisterQueuedFunctionRequest : PlayFabRequestCommon
	{
		// Token: 0x0400099B RID: 2459
		public string ConnectionString;

		// Token: 0x0400099C RID: 2460
		public string FunctionName;

		// Token: 0x0400099D RID: 2461
		public string QueueName;
	}
}
