using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001AF RID: 431
	[Serializable]
	public class PostFunctionResultForScheduledTaskRequest : PlayFabRequestCommon
	{
		// Token: 0x0400098E RID: 2446
		public EntityKey Entity;

		// Token: 0x0400098F RID: 2447
		public ExecuteFunctionResult FunctionResult;

		// Token: 0x04000990 RID: 2448
		public NameIdentifier ScheduledTaskId;
	}
}
