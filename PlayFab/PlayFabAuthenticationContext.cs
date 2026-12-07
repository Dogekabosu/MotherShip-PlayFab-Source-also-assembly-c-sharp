using System;

namespace PlayFab
{
	// Token: 0x02000041 RID: 65
	public sealed class PlayFabAuthenticationContext
	{
		// Token: 0x06000413 RID: 1043 RVA: 0x00018ED0 File Offset: 0x000170D0
		public PlayFabAuthenticationContext()
		{
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00018ED8 File Offset: 0x000170D8
		public PlayFabAuthenticationContext(string clientSessionTicket, string entityToken, string playFabId, string entityId, string entityType) : this()
		{
			this.ClientSessionTicket = clientSessionTicket;
			this.PlayFabId = playFabId;
			this.EntityToken = entityToken;
			this.EntityId = entityId;
			this.EntityType = entityType;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00018F05 File Offset: 0x00017105
		public void CopyFrom(PlayFabAuthenticationContext other)
		{
			this.ClientSessionTicket = other.ClientSessionTicket;
			this.PlayFabId = other.PlayFabId;
			this.EntityToken = other.EntityToken;
			this.EntityId = other.EntityId;
			this.EntityType = other.EntityType;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00018F43 File Offset: 0x00017143
		public bool IsClientLoggedIn()
		{
			return !string.IsNullOrEmpty(this.ClientSessionTicket);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00018F53 File Offset: 0x00017153
		public bool IsEntityLoggedIn()
		{
			return !string.IsNullOrEmpty(this.EntityToken);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00018F63 File Offset: 0x00017163
		public void ForgetAllCredentials()
		{
			this.PlayFabId = null;
			this.ClientSessionTicket = null;
			this.EntityToken = null;
			this.EntityId = null;
			this.EntityType = null;
		}

		// Token: 0x040003E0 RID: 992
		public string ClientSessionTicket;

		// Token: 0x040003E1 RID: 993
		public string PlayFabId;

		// Token: 0x040003E2 RID: 994
		public string EntityToken;

		// Token: 0x040003E3 RID: 995
		public string EntityId;

		// Token: 0x040003E4 RID: 996
		public string EntityType;
	}
}
