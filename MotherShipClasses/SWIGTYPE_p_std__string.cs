using System;
using System.Runtime.InteropServices;

// Token: 0x02000263 RID: 611
public class SWIGTYPE_p_std__string
{
	// Token: 0x06003DC8 RID: 15816 RVA: 0x0006112F File Offset: 0x0005F32F
	internal SWIGTYPE_p_std__string(IntPtr cPtr, bool futureUse)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003DC9 RID: 15817 RVA: 0x00061144 File Offset: 0x0005F344
	protected SWIGTYPE_p_std__string()
	{
		this.swigCPtr = new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DCA RID: 15818 RVA: 0x0006115D File Offset: 0x0005F35D
	internal static HandleRef getCPtr(SWIGTYPE_p_std__string obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DCB RID: 15819 RVA: 0x00061174 File Offset: 0x0005F374
	internal static HandleRef swigRelease(SWIGTYPE_p_std__string obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0400055B RID: 1371
	private HandleRef swigCPtr;
}
