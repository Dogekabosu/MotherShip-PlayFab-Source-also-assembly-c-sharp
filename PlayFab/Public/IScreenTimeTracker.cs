using System;

namespace PlayFab.Public
{
	// Token: 0x02000177 RID: 375
	public interface IScreenTimeTracker
	{
		// Token: 0x060005C4 RID: 1476
		void OnEnable();

		// Token: 0x060005C5 RID: 1477
		void OnDisable();

		// Token: 0x060005C6 RID: 1478
		void OnDestroy();

		// Token: 0x060005C7 RID: 1479
		void OnApplicationQuit();

		// Token: 0x060005C8 RID: 1480
		void OnApplicationFocus(bool isFocused);

		// Token: 0x060005C9 RID: 1481
		void ClientSessionStart(string entityId, string entityType, string playFabUserId);

		// Token: 0x060005CA RID: 1482
		void Send();
	}
}
