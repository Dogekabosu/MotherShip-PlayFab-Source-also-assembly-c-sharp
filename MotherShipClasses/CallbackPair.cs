using System;

// Token: 0x020002D6 RID: 726
public class CallbackPair<T>
{
	// Token: 0x04000633 RID: 1587
	public Action<T> successCallback;

	// Token: 0x04000634 RID: 1588
	public Action<MothershipError, int> errorCallback;
}
