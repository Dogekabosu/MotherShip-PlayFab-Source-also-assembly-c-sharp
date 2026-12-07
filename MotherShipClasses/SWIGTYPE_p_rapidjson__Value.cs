using System;
using System.Runtime.InteropServices;

// Token: 0x0200025A RID: 602
public class SWIGTYPE_p_rapidjson__Value
{
	// Token: 0x06003DA4 RID: 15780 RVA: 0x00060DF3 File Offset: 0x0005EFF3
	internal SWIGTYPE_p_rapidjson__Value(IntPtr cPtr, bool futureUse)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003DA5 RID: 15781 RVA: 0x00060E08 File Offset: 0x0005F008
	protected SWIGTYPE_p_rapidjson__Value()
	{
		this.swigCPtr = new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DA6 RID: 15782 RVA: 0x00060E21 File Offset: 0x0005F021
	internal static HandleRef getCPtr(SWIGTYPE_p_rapidjson__Value obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DA7 RID: 15783 RVA: 0x00060E38 File Offset: 0x0005F038
	internal static HandleRef swigRelease(SWIGTYPE_p_rapidjson__Value obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x04000552 RID: 1362
	private HandleRef swigCPtr;
}
