using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000215 RID: 533
	[Serializable]
	public class GetCharacterDataResult : PlayFabResultCommon
	{
		// Token: 0x04000C7F RID: 3199
		public string CharacterId;

		// Token: 0x04000C80 RID: 3200
		public Dictionary<string, UserDataRecord> Data;

		// Token: 0x04000C81 RID: 3201
		public uint DataVersion;
	}
}
