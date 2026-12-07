using System;
using System.Runtime.InteropServices;

// Token: 0x020000CC RID: 204
public class GetMatchmakingStatusFailedError : MothershipError
{
	// Token: 0x0600096B RID: 2411 RVA: 0x0001E4EC File Offset: 0x0001C6EC
	internal GetMatchmakingStatusFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetMatchmakingStatusFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600096C RID: 2412 RVA: 0x0001E508 File Offset: 0x0001C708
	internal static HandleRef getCPtr(GetMatchmakingStatusFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600096D RID: 2413 RVA: 0x0001E51F File Offset: 0x0001C71F
	internal static HandleRef swigRelease(GetMatchmakingStatusFailedError obj)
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

	// Token: 0x0600096E RID: 2414 RVA: 0x0001E558 File Offset: 0x0001C758
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetMatchmakingStatusFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600096F RID: 2415 RVA: 0x0001E5D8 File Offset: 0x0001C7D8
	public GetMatchmakingStatusFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_GetMatchmakingStatusFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000970 RID: 2416 RVA: 0x0001E5F8 File Offset: 0x0001C7F8
	public GetMatchmakingStatusFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_GetMatchmakingStatusFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000971 RID: 2417 RVA: 0x0001E616 File Offset: 0x0001C816
	public GetMatchmakingStatusFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_GetMatchmakingStatusFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001E8 RID: 488
	private HandleRef swigCPtr;
}
