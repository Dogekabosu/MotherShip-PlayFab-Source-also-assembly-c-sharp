using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200024C RID: 588
	[Serializable]
	public class GetPlayFabIDsFromNintendoSwitchDeviceIdsResult : PlayFabResultCommon
	{
		// Token: 0x04000D05 RID: 3333
		public List<NintendoSwitchPlayFabIdPair> Data;
	}
}
