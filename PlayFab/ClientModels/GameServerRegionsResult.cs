using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200020B RID: 523
	[Serializable]
	public class GameServerRegionsResult : PlayFabResultCommon
	{
		// Token: 0x04000C6C RID: 3180
		public List<RegionInfo> Regions;
	}
}
