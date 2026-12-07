using System;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x0200005D RID: 93
	[Serializable]
	public class EntityLineage : PlayFabBaseModel
	{
		// Token: 0x04000446 RID: 1094
		public string CharacterId;

		// Token: 0x04000447 RID: 1095
		public string GroupId;

		// Token: 0x04000448 RID: 1096
		public string MasterPlayerAccountId;

		// Token: 0x04000449 RID: 1097
		public string NamespaceId;

		// Token: 0x0400044A RID: 1098
		public string TitleId;

		// Token: 0x0400044B RID: 1099
		public string TitlePlayerAccountId;
	}
}
