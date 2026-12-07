using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000062 RID: 98
	[Serializable]
	public class EntityStatisticValue : PlayFabBaseModel
	{
		// Token: 0x04000467 RID: 1127
		public Dictionary<string, EntityStatisticChildValue> ChildStatistics;

		// Token: 0x04000468 RID: 1128
		public string Metadata;

		// Token: 0x04000469 RID: 1129
		public string Name;

		// Token: 0x0400046A RID: 1130
		public int? Value;

		// Token: 0x0400046B RID: 1131
		public int Version;
	}
}
