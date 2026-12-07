using System;
using PlayFab.SharedModels;

namespace PlayFab.AuthenticationModels
{
	// Token: 0x02000355 RID: 853
	[Serializable]
	public class EntityLineage : PlayFabBaseModel
	{
		// Token: 0x04001268 RID: 4712
		public string CharacterId;

		// Token: 0x04001269 RID: 4713
		public string GroupId;

		// Token: 0x0400126A RID: 4714
		public string MasterPlayerAccountId;

		// Token: 0x0400126B RID: 4715
		public string NamespaceId;

		// Token: 0x0400126C RID: 4716
		public string TitleId;

		// Token: 0x0400126D RID: 4717
		public string TitlePlayerAccountId;
	}
}
