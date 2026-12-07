using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000245 RID: 581
	[Serializable]
	public class GetPlayFabIDsFromGenericIDsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000CFE RID: 3326
		public List<GenericServiceId> GenericIDs;
	}
}
