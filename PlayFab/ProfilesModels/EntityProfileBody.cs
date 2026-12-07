using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x0200005F RID: 95
	[Serializable]
	public class EntityProfileBody : PlayFabBaseModel
	{
		// Token: 0x04000452 RID: 1106
		public string AvatarUrl;

		// Token: 0x04000453 RID: 1107
		public DateTime Created;

		// Token: 0x04000454 RID: 1108
		public string DisplayName;

		// Token: 0x04000455 RID: 1109
		public EntityKey Entity;

		// Token: 0x04000456 RID: 1110
		public string EntityChain;

		// Token: 0x04000457 RID: 1111
		public List<string> ExperimentVariants;

		// Token: 0x04000458 RID: 1112
		public Dictionary<string, EntityProfileFileMetadata> Files;

		// Token: 0x04000459 RID: 1113
		public string Language;

		// Token: 0x0400045A RID: 1114
		public string LeaderboardMetadata;

		// Token: 0x0400045B RID: 1115
		public EntityLineage Lineage;

		// Token: 0x0400045C RID: 1116
		public Dictionary<string, EntityDataObject> Objects;

		// Token: 0x0400045D RID: 1117
		public List<EntityPermissionStatement> Permissions;

		// Token: 0x0400045E RID: 1118
		public Dictionary<string, EntityStatisticValue> Statistics;

		// Token: 0x0400045F RID: 1119
		public int VersionNumber;
	}
}
