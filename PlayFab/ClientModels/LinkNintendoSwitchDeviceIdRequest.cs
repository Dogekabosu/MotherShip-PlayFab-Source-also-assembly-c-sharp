using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000287 RID: 647
	[Serializable]
	public class LinkNintendoSwitchDeviceIdRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D7B RID: 3451
		public bool? ForceLink;

		// Token: 0x04000D7C RID: 3452
		public string NintendoSwitchDeviceId;
	}
}
