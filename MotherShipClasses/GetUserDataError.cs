using System;
using System.Runtime.InteropServices;

// Token: 0x020000FB RID: 251
public class GetUserDataError : MothershipError
{
	// Token: 0x06000B34 RID: 2868 RVA: 0x00024480 File Offset: 0x00022680
	internal GetUserDataError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetUserDataError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000B35 RID: 2869 RVA: 0x0002449C File Offset: 0x0002269C
	internal static HandleRef getCPtr(GetUserDataError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000B36 RID: 2870 RVA: 0x000244B3 File Offset: 0x000226B3
	internal static HandleRef swigRelease(GetUserDataError obj)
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

	// Token: 0x06000B37 RID: 2871 RVA: 0x000244EC File Offset: 0x000226EC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetUserDataError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000B38 RID: 2872 RVA: 0x0002456C File Offset: 0x0002276C
	public GetUserDataError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_GetUserDataError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000B39 RID: 2873 RVA: 0x0002458C File Offset: 0x0002278C
	public GetUserDataError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_GetUserDataError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000B3A RID: 2874 RVA: 0x000245AA File Offset: 0x000227AA
	public GetUserDataError(string message, int statusCode) : this(MothershipApiPINVOKE.new_GetUserDataError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000256 RID: 598
	private HandleRef swigCPtr;
}
