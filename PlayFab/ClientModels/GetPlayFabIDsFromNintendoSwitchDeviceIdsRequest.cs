using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200024B RID: 587
	[Serializable]
	public class GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D04 RID: 3332
		public List<string> NintendoSwitchDeviceIds;
	}
}
