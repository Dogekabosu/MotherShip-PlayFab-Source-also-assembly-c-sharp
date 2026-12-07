using System;
using System.Runtime.InteropServices;

// Token: 0x02000262 RID: 610
public class SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipWebSocketMessage_t
{
	// Token: 0x06003DC4 RID: 15812 RVA: 0x000610D3 File Offset: 0x0005F2D3
	internal SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipWebSocketMessage_t(IntPtr cPtr, bool futureUse)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003DC5 RID: 15813 RVA: 0x000610E8 File Offset: 0x0005F2E8
	protected SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipWebSocketMessage_t()
	{
		this.swigCPtr = new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DC6 RID: 15814 RVA: 0x00061101 File Offset: 0x0005F301
	internal static HandleRef getCPtr(SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipWebSocketMessage_t obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DC7 RID: 15815 RVA: 0x00061118 File Offset: 0x0005F318
	internal static HandleRef swigRelease(SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipWebSocketMessage_t obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0400055A RID: 1370
	private HandleRef swigCPtr;
}
