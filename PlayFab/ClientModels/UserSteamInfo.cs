using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200033E RID: 830
	[Serializable]
	public class UserSteamInfo : PlayFabBaseModel
	{
		// Token: 0x04000FEC RID: 4076
		public TitleActivationStatus? SteamActivationStatus;

		// Token: 0x04000FED RID: 4077
		public string SteamCountry;

		// Token: 0x04000FEE RID: 4078
		public Currency? SteamCurrency;

		// Token: 0x04000FEF RID: 4079
		public string SteamId;

		// Token: 0x04000FF0 RID: 4080
		public string SteamName;
	}
}
