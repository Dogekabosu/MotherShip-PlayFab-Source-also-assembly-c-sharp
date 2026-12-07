using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200019B RID: 411
	[Serializable]
	public class ExecuteFunctionRequest : PlayFabRequestCommon
	{
		// Token: 0x0400092F RID: 2351
		public EntityKey Entity;

		// Token: 0x04000930 RID: 2352
		public string FunctionName;

		// Token: 0x04000931 RID: 2353
		public object FunctionParameter;

		// Token: 0x04000932 RID: 2354
		public bool? GeneratePlayStreamEvent;
	}
}
