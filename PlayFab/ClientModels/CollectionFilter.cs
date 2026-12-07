using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001EA RID: 490
	[Serializable]
	public class CollectionFilter : PlayFabBaseModel
	{
		// Token: 0x04000A67 RID: 2663
		public List<Container_Dictionary_String_String> Excludes;

		// Token: 0x04000A68 RID: 2664
		public List<Container_Dictionary_String_String> Includes;
	}
}
