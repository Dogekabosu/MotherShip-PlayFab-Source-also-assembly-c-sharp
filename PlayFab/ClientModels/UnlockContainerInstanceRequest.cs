using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200031B RID: 795
	[Serializable]
	public class UnlockContainerInstanceRequest : PlayFabRequestCommon
	{
		// Token: 0x04000F7F RID: 3967
		public string CatalogVersion;

		// Token: 0x04000F80 RID: 3968
		public string CharacterId;

		// Token: 0x04000F81 RID: 3969
		public string ContainerItemInstanceId;

		// Token: 0x04000F82 RID: 3970
		public string KeyItemInstanceId;
	}
}
