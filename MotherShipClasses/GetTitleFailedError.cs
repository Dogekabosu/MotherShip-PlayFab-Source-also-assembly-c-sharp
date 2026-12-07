using System;
using System.Runtime.InteropServices;

// Token: 0x020000F1 RID: 241
public class GetTitleFailedError : MothershipError
{
	// Token: 0x06000AD7 RID: 2775 RVA: 0x000230B4 File Offset: 0x000212B4
	internal GetTitleFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetTitleFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000AD8 RID: 2776 RVA: 0x000230D0 File Offset: 0x000212D0
	internal static HandleRef getCPtr(GetTitleFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000AD9 RID: 2777 RVA: 0x000230E7 File Offset: 0x000212E7
	internal static HandleRef swigRelease(GetTitleFailedError obj)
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

	// Token: 0x06000ADA RID: 2778 RVA: 0x00023120 File Offset: 0x00021320
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetTitleFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000ADB RID: 2779 RVA: 0x000231A0 File Offset: 0x000213A0
	public GetTitleFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_GetTitleFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000ADC RID: 2780 RVA: 0x000231C0 File Offset: 0x000213C0
	public GetTitleFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_GetTitleFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000ADD RID: 2781 RVA: 0x000231DE File Offset: 0x000213DE
	public GetTitleFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_GetTitleFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000240 RID: 576
	private HandleRef swigCPtr;
}
