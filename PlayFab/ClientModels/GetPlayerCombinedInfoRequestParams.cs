using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000230 RID: 560
	[Serializable]
	public class GetPlayerCombinedInfoRequestParams : PlayFabBaseModel
	{
		// Token: 0x04000CCA RID: 3274
		public bool GetCharacterInventories;

		// Token: 0x04000CCB RID: 3275
		public bool GetCharacterList;

		// Token: 0x04000CCC RID: 3276
		public bool GetPlayerProfile;

		// Token: 0x04000CCD RID: 3277
		public bool GetPlayerStatistics;

		// Token: 0x04000CCE RID: 3278
		public bool GetTitleData;

		// Token: 0x04000CCF RID: 3279
		public bool GetUserAccountInfo;

		// Token: 0x04000CD0 RID: 3280
		public bool GetUserData;

		// Token: 0x04000CD1 RID: 3281
		public bool GetUserInventory;

		// Token: 0x04000CD2 RID: 3282
		public bool GetUserReadOnlyData;

		// Token: 0x04000CD3 RID: 3283
		public bool GetUserVirtualCurrency;

		// Token: 0x04000CD4 RID: 3284
		public List<string> PlayerStatisticNames;

		// Token: 0x04000CD5 RID: 3285
		public PlayerProfileViewConstraints ProfileConstraints;

		// Token: 0x04000CD6 RID: 3286
		public List<string> TitleDataKeys;

		// Token: 0x04000CD7 RID: 3287
		public List<string> UserDataKeys;

		// Token: 0x04000CD8 RID: 3288
		public List<string> UserReadOnlyDataKeys;
	}
}
