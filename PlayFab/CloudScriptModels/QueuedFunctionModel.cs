using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001B2 RID: 434
	[Serializable]
	public class QueuedFunctionModel : PlayFabBaseModel
	{
		// Token: 0x04000996 RID: 2454
		public string ConnectionString;

		// Token: 0x04000997 RID: 2455
		public string FunctionName;

		// Token: 0x04000998 RID: 2456
		public string QueueName;
	}
}
