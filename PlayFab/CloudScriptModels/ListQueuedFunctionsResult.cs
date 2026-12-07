using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001A4 RID: 420
	[Serializable]
	public class ListQueuedFunctionsResult : PlayFabResultCommon
	{
		// Token: 0x04000946 RID: 2374
		public List<QueuedFunctionModel> Functions;
	}
}
