using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002EE RID: 750
	[Serializable]
	public class SteamPlayFabIdPair : PlayFabBaseModel
	{
		// Token: 0x04000F21 RID: 3873
		public string PlayFabId;

		// Token: 0x04000F22 RID: 3874
		public string SteamStringId;
	}
}
