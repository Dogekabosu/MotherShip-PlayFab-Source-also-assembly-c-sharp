using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000256 RID: 598
	[Serializable]
	public class GetPublisherDataResult : PlayFabResultCommon
	{
		// Token: 0x04000D11 RID: 3345
		public Dictionary<string, string> Data;
	}
}
