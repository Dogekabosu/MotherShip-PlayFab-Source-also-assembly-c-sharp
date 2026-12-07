using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000246 RID: 582
	[Serializable]
	public class GetPlayFabIDsFromGenericIDsResult : PlayFabResultCommon
	{
		// Token: 0x04000CFF RID: 3327
		public List<GenericPlayFabIdPair> Data;
	}
}
