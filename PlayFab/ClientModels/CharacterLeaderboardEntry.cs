using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001E7 RID: 487
	[Serializable]
	public class CharacterLeaderboardEntry : PlayFabBaseModel
	{
		// Token: 0x04000A59 RID: 2649
		public string CharacterId;

		// Token: 0x04000A5A RID: 2650
		public string CharacterName;

		// Token: 0x04000A5B RID: 2651
		public string CharacterType;

		// Token: 0x04000A5C RID: 2652
		public string DisplayName;

		// Token: 0x04000A5D RID: 2653
		public string PlayFabId;

		// Token: 0x04000A5E RID: 2654
		public int Position;

		// Token: 0x04000A5F RID: 2655
		public int StatValue;
	}
}
