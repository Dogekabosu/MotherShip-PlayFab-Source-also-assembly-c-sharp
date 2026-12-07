using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001A3 RID: 419
	[Serializable]
	public class ListHttpFunctionsResult : PlayFabResultCommon
	{
		// Token: 0x04000945 RID: 2373
		public List<HttpFunctionModel> Functions;
	}
}
