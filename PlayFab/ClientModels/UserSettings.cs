using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200033D RID: 829
	[Serializable]
	public class UserSettings : PlayFabBaseModel
	{
		// Token: 0x04000FE9 RID: 4073
		public bool GatherDeviceInfo;

		// Token: 0x04000FEA RID: 4074
		public bool GatherFocusInfo;

		// Token: 0x04000FEB RID: 4075
		public bool NeedsAttribution;
	}
}
