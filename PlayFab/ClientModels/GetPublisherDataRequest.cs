using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000255 RID: 597
	[Serializable]
	public class GetPublisherDataRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D10 RID: 3344
		public List<string> Keys;
	}
}
