using System;
using System.Runtime.InteropServices;

// Token: 0x0200025E RID: 606
public class SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequestCompleteDelegateWrapper_t
{
	// Token: 0x06003DB4 RID: 15796 RVA: 0x00060F63 File Offset: 0x0005F163
	internal SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequestCompleteDelegateWrapper_t(IntPtr cPtr, bool futureUse)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003DB5 RID: 15797 RVA: 0x00060F78 File Offset: 0x0005F178
	protected SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequestCompleteDelegateWrapper_t()
	{
		this.swigCPtr = new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DB6 RID: 15798 RVA: 0x00060F91 File Offset: 0x0005F191
	internal static HandleRef getCPtr(SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequestCompleteDelegateWrapper_t obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DB7 RID: 15799 RVA: 0x00060FA8 File Offset: 0x0005F1A8
	internal static HandleRef swigRelease(SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipRequestCompleteDelegateWrapper_t obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x04000556 RID: 1366
	private HandleRef swigCPtr;
}
