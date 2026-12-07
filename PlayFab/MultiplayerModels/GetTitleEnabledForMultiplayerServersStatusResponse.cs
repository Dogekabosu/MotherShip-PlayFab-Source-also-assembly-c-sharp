using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000CB RID: 203
	[Serializable]
	public class GetTitleEnabledForMultiplayerServersStatusResponse : PlayFabResultCommon
	{
		// Token: 0x040005D3 RID: 1491
		public TitleMultiplayerServerEnabledStatus? Status;
	}
}
