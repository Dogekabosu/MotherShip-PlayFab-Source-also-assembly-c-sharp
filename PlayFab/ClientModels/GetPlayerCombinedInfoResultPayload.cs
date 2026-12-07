using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000232 RID: 562
	[Serializable]
	public class GetPlayerCombinedInfoResultPayload : PlayFabBaseModel
	{
		// Token: 0x04000CDB RID: 3291
		public UserAccountInfo AccountInfo;

		// Token: 0x04000CDC RID: 3292
		public List<CharacterInventory> CharacterInventories;

		// Token: 0x04000CDD RID: 3293
		public List<CharacterResult> CharacterList;

		// Token: 0x04000CDE RID: 3294
		public PlayerProfileModel PlayerProfile;

		// Token: 0x04000CDF RID: 3295
		public List<StatisticValue> PlayerStatistics;

		// Token: 0x04000CE0 RID: 3296
		public Dictionary<string, string> TitleData;

		// Token: 0x04000CE1 RID: 3297
		public Dictionary<string, UserDataRecord> UserData;

		// Token: 0x04000CE2 RID: 3298
		public uint UserDataVersion;

		// Token: 0x04000CE3 RID: 3299
		public List<ItemInstance> UserInventory;

		// Token: 0x04000CE4 RID: 3300
		public Dictionary<string, UserDataRecord> UserReadOnlyData;

		// Token: 0x04000CE5 RID: 3301
		public uint UserReadOnlyDataVersion;

		// Token: 0x04000CE6 RID: 3302
		public Dictionary<string, int> UserVirtualCurrency;

		// Token: 0x04000CE7 RID: 3303
		public Dictionary<string, VirtualCurrencyRechargeTime> UserVirtualCurrencyRechargeTimes;
	}
}
