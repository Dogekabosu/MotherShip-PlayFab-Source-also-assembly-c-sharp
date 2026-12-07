using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001AD RID: 429
	[Serializable]
	public class PostFunctionResultForFunctionExecutionRequest : PlayFabRequestCommon
	{
		// Token: 0x04000988 RID: 2440
		public EntityKey Entity;

		// Token: 0x04000989 RID: 2441
		public ExecuteFunctionResult FunctionResult;
	}
}
