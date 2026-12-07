using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000AE RID: 174
	[Serializable]
	public class EnableMultiplayerServersForTitleResponse : PlayFabResultCommon
	{
		// Token: 0x04000577 RID: 1399
		public TitleMultiplayerServerEnabledStatus? Status;
	}
}
