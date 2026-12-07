using System;
using System.Runtime.InteropServices;

// Token: 0x02000258 RID: 600
public class SWIGTYPE_p_rapidjson__Document
{
	// Token: 0x06003D9C RID: 15772 RVA: 0x00060D3B File Offset: 0x0005EF3B
	internal SWIGTYPE_p_rapidjson__Document(IntPtr cPtr, bool futureUse)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003D9D RID: 15773 RVA: 0x00060D50 File Offset: 0x0005EF50
	protected SWIGTYPE_p_rapidjson__Document()
	{
		this.swigCPtr = new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003D9E RID: 15774 RVA: 0x00060D69 File Offset: 0x0005EF69
	internal static HandleRef getCPtr(SWIGTYPE_p_rapidjson__Document obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003D9F RID: 15775 RVA: 0x00060D80 File Offset: 0x0005EF80
	internal static HandleRef swigRelease(SWIGTYPE_p_rapidjson__Document obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x04000550 RID: 1360
	private HandleRef swigCPtr;
}
