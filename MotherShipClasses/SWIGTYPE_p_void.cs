using System;
using System.Runtime.InteropServices;

// Token: 0x02000266 RID: 614
public class SWIGTYPE_p_void
{
	// Token: 0x06003DD4 RID: 15828 RVA: 0x00061243 File Offset: 0x0005F443
	internal SWIGTYPE_p_void(IntPtr cPtr, bool futureUse)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003DD5 RID: 15829 RVA: 0x00061258 File Offset: 0x0005F458
	protected SWIGTYPE_p_void()
	{
		this.swigCPtr = new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DD6 RID: 15830 RVA: 0x00061271 File Offset: 0x0005F471
	internal static HandleRef getCPtr(SWIGTYPE_p_void obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DD7 RID: 15831 RVA: 0x00061288 File Offset: 0x0005F488
	internal static HandleRef swigRelease(SWIGTYPE_p_void obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0400055E RID: 1374
	private HandleRef swigCPtr;
}
