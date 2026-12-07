using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000244 RID: 580
	[Serializable]
	public class GetPlayFabIDsFromGameCenterIDsResult : PlayFabResultCommon
	{
		// Token: 0x04000CFD RID: 3325
		public List<GameCenterPlayFabIdPair> Data;
	}
}
