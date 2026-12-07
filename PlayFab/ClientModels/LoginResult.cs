using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000298 RID: 664
	[Serializable]
	public class LoginResult : PlayFabLoginResultCommon
	{
		// Token: 0x04000DAB RID: 3499
		public EntityTokenResponse EntityToken;

		// Token: 0x04000DAC RID: 3500
		public GetPlayerCombinedInfoResultPayload InfoResultPayload;

		// Token: 0x04000DAD RID: 3501
		public DateTime? LastLoginTime;

		// Token: 0x04000DAE RID: 3502
		public bool NewlyCreated;

		// Token: 0x04000DAF RID: 3503
		public string PlayFabId;

		// Token: 0x04000DB0 RID: 3504
		public string SessionTicket;

		// Token: 0x04000DB1 RID: 3505
		public UserSettings SettingsForUser;

		// Token: 0x04000DB2 RID: 3506
		public TreatmentAssignment TreatmentAssignment;
	}
}
