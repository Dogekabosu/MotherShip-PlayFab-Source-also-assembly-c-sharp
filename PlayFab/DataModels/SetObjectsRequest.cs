using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200018F RID: 399
	[Serializable]
	public class SetObjectsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000806 RID: 2054
		public EntityKey Entity;

		// Token: 0x04000807 RID: 2055
		public int? ExpectedProfileVersion;

		// Token: 0x04000808 RID: 2056
		public List<SetObject> Objects;
	}
}
