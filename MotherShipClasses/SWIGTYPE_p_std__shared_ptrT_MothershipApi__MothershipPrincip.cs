using System;
using System.Runtime.InteropServices;

// Token: 0x0200025D RID: 605
public class SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipPrincipal_t
{
	// Token: 0x06003DB0 RID: 15792 RVA: 0x00060F07 File Offset: 0x0005F107
	internal SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipPrincipal_t(IntPtr cPtr, bool futureUse)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003DB1 RID: 15793 RVA: 0x00060F1C File Offset: 0x0005F11C
	protected SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipPrincipal_t()
	{
		this.swigCPtr = new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DB2 RID: 15794 RVA: 0x00060F35 File Offset: 0x0005F135
	internal static HandleRef getCPtr(SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipPrincipal_t obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DB3 RID: 15795 RVA: 0x00060F4C File Offset: 0x0005F14C
	internal static HandleRef swigRelease(SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipPrincipal_t obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x04000555 RID: 1365
	private HandleRef swigCPtr;
}
