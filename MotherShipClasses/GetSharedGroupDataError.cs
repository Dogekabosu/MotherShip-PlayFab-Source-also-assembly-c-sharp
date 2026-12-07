using System;
using System.Runtime.InteropServices;

// Token: 0x020000E9 RID: 233
public class GetSharedGroupDataError : MothershipError
{
	// Token: 0x06000A8C RID: 2700 RVA: 0x00022174 File Offset: 0x00020374
	internal GetSharedGroupDataError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetSharedGroupDataError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000A8D RID: 2701 RVA: 0x00022190 File Offset: 0x00020390
	internal static HandleRef getCPtr(GetSharedGroupDataError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000A8E RID: 2702 RVA: 0x000221A7 File Offset: 0x000203A7
	internal static HandleRef swigRelease(GetSharedGroupDataError obj)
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

	// Token: 0x06000A8F RID: 2703 RVA: 0x000221E0 File Offset: 0x000203E0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetSharedGroupDataError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000A90 RID: 2704 RVA: 0x00022260 File Offset: 0x00020460
	public GetSharedGroupDataError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_GetSharedGroupDataError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000A91 RID: 2705 RVA: 0x00022280 File Offset: 0x00020480
	public GetSharedGroupDataError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_GetSharedGroupDataError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000A92 RID: 2706 RVA: 0x0002229E File Offset: 0x0002049E
	public GetSharedGroupDataError(string message, int statusCode) : this(MothershipApiPINVOKE.new_GetSharedGroupDataError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000230 RID: 560
	private HandleRef swigCPtr;
}
