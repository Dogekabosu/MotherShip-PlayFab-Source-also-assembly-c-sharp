using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001FC RID: 508
	[Serializable]
	public class DeviceInfoRequest : PlayFabRequestCommon
	{
		// Token: 0x04000C2C RID: 3116
		public Dictionary<string, object> Info;
	}
}
