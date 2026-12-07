using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001AC RID: 428
	[Serializable]
	public class PostFunctionResultForEntityTriggeredActionRequest : PlayFabRequestCommon
	{
		// Token: 0x04000986 RID: 2438
		public EntityKey Entity;

		// Token: 0x04000987 RID: 2439
		public ExecuteFunctionResult FunctionResult;
	}
}
