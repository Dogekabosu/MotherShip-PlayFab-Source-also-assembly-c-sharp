using System;
using UnityEngine;

// Token: 0x020002EC RID: 748
public class MothershipSharedSettings : ScriptableObject
{
	// Token: 0x04000668 RID: 1640
	public string TitleId;

	// Token: 0x04000669 RID: 1641
	public string EnvironmentId;

	// Token: 0x0400066A RID: 1642
	public string DeploymentId;

	// Token: 0x0400066B RID: 1643
	public string BaseUrl = "https://aa-mothership.com";

	// Token: 0x0400066C RID: 1644
	public string WebSocketUrl = "wss://r1o4m3joxf.execute-api.us-west-2.amazonaws.com/prod-GT-ws-stage/";

	// Token: 0x0400066D RID: 1645
	public string ServerApiKey;

	// Token: 0x0400066E RID: 1646
	public bool Enabled;

	// Token: 0x0400066F RID: 1647
	public bool RequestLoggingEnabled;
}
