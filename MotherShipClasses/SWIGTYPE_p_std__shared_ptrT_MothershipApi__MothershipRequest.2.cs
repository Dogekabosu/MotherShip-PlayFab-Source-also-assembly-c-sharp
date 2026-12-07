using System;
using System.Runtime.InteropServices;

// Token: 0x0200025F RID: 607
public class SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequest_t
{
	// Token: 0x06003DB8 RID: 15800 RVA: 0x00060FBF File Offset: 0x0005F1BF
	internal SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequest_t(IntPtr cPtr, bool futureUse)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003DB9 RID: 15801 RVA: 0x00060FD4 File Offset: 0x0005F1D4
	protected SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequest_t()
	{
		this.swigCPtr = new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DBA RID: 15802 RVA: 0x00060FED File Offset: 0x0005F1ED
	internal static HandleRef getCPtr(SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequest_t obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DBB RID: 15803 RVA: 0x00061004 File Offset: 0x0005F204
	internal static HandleRef swigRelease(SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequest_t obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x04000557 RID: 1367
	private HandleRef swigCPtr;
}
