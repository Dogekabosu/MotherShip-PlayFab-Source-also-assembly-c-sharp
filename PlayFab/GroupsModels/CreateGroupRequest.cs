using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000131 RID: 305
	[Serializable]
	public class CreateGroupRequest : PlayFabRequestCommon
	{
		// Token: 0x040006EB RID: 1771
		public EntityKey Entity;

		// Token: 0x040006EC RID: 1772
		public string GroupName;
	}
}
