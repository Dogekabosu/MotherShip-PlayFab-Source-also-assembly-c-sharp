using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001B3 RID: 435
	[Serializable]
	public class RegisterHttpFunctionRequest : PlayFabRequestCommon
	{
		// Token: 0x04000999 RID: 2457
		public string FunctionName;

		// Token: 0x0400099A RID: 2458
		public string FunctionUrl;
	}
}
