using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001A2 RID: 418
	[Serializable]
	public class ListFunctionsResult : PlayFabResultCommon
	{
		// Token: 0x04000944 RID: 2372
		public List<FunctionModel> Functions;
	}
}
