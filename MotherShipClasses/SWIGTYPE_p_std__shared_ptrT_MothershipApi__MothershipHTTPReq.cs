using System;
using System.Runtime.InteropServices;

// Token: 0x0200025B RID: 603
public class SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t
{
	// Token: 0x06003DA8 RID: 15784 RVA: 0x00060E4F File Offset: 0x0005F04F
	internal SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(IntPtr cPtr, bool futureUse)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003DA9 RID: 15785 RVA: 0x00060E64 File Offset: 0x0005F064
	protected SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t()
	{
		this.swigCPtr = new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DAA RID: 15786 RVA: 0x00060E7D File Offset: 0x0005F07D
	internal static HandleRef getCPtr(SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DAB RID: 15787 RVA: 0x00060E94 File Offset: 0x0005F094
	internal static HandleRef swigRelease(SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x04000553 RID: 1363
	private HandleRef swigCPtr;
}
