using System;
using System.Runtime.InteropServices;

// Token: 0x02000259 RID: 601
public class SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t
{
	// Token: 0x06003DA0 RID: 15776 RVA: 0x00060D97 File Offset: 0x0005EF97
	internal SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t(IntPtr cPtr, bool futureUse)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003DA1 RID: 15777 RVA: 0x00060DAC File Offset: 0x0005EFAC
	protected SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t()
	{
		this.swigCPtr = new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DA2 RID: 15778 RVA: 0x00060DC5 File Offset: 0x0005EFC5
	internal static HandleRef getCPtr(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DA3 RID: 15779 RVA: 0x00060DDC File Offset: 0x0005EFDC
	internal static HandleRef swigRelease(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x04000551 RID: 1361
	private HandleRef swigCPtr;
}
