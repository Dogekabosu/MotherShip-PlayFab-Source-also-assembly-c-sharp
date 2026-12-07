using System;
using System.Runtime.InteropServices;

// Token: 0x0200012F RID: 303
public class ListEnvironmentsError : MothershipError
{
	// Token: 0x06000E5E RID: 3678 RVA: 0x0002D098 File Offset: 0x0002B298
	internal ListEnvironmentsError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListEnvironmentsError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000E5F RID: 3679 RVA: 0x0002D0B4 File Offset: 0x0002B2B4
	internal static HandleRef getCPtr(ListEnvironmentsError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000E60 RID: 3680 RVA: 0x0002D0CB File Offset: 0x0002B2CB
	internal static HandleRef swigRelease(ListEnvironmentsError obj)
	{
		if (obj == null)
		{
			return new HandleRef(null, IntPtr.Zero);
		}
		if (!obj.swigCMemOwn)
		{
			throw new ApplicationException("Cannot release ownership as memory is not owned");
		}
		HandleRef result = obj.swigCPtr;
		obj.swigCMemOwn = false;
		obj.Dispose();
		return result;
	}

	// Token: 0x06000E61 RID: 3681 RVA: 0x0002D104 File Offset: 0x0002B304
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListEnvironmentsError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000E62 RID: 3682 RVA: 0x0002D184 File Offset: 0x0002B384
	public ListEnvironmentsError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_ListEnvironmentsError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E63 RID: 3683 RVA: 0x0002D1A4 File Offset: 0x0002B3A4
	public ListEnvironmentsError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_ListEnvironmentsError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E64 RID: 3684 RVA: 0x0002D1C2 File Offset: 0x0002B3C2
	public ListEnvironmentsError(string message, int statusCode) : this(MothershipApiPINVOKE.new_ListEnvironmentsError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002C4 RID: 708
	private HandleRef swigCPtr;
}
