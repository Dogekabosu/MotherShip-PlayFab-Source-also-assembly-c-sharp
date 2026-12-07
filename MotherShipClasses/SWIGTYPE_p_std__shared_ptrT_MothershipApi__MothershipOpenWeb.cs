using System;
using System.Runtime.InteropServices;

// Token: 0x0200025C RID: 604
public class SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipOpenWebSocketEventArgs_t
{
	// Token: 0x06003DAC RID: 15788 RVA: 0x00060EAB File Offset: 0x0005F0AB
	internal SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipOpenWebSocketEventArgs_t(IntPtr cPtr, bool futureUse)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003DAD RID: 15789 RVA: 0x00060EC0 File Offset: 0x0005F0C0
	protected SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipOpenWebSocketEventArgs_t()
	{
		this.swigCPtr = new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DAE RID: 15790 RVA: 0x00060ED9 File Offset: 0x0005F0D9
	internal static HandleRef getCPtr(SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipOpenWebSocketEventArgs_t obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DAF RID: 15791 RVA: 0x00060EF0 File Offset: 0x0005F0F0
	internal static HandleRef swigRelease(SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipOpenWebSocketEventArgs_t obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x04000554 RID: 1364
	private HandleRef swigCPtr;
}
