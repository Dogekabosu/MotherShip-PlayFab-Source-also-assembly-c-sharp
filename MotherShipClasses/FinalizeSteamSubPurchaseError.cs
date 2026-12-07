using System;
using System.Runtime.InteropServices;

// Token: 0x020000B1 RID: 177
public class FinalizeSteamSubPurchaseError : MothershipError
{
	// Token: 0x0600082E RID: 2094 RVA: 0x0001A898 File Offset: 0x00018A98
	internal FinalizeSteamSubPurchaseError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.FinalizeSteamSubPurchaseError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600082F RID: 2095 RVA: 0x0001A8B4 File Offset: 0x00018AB4
	internal static HandleRef getCPtr(FinalizeSteamSubPurchaseError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000830 RID: 2096 RVA: 0x0001A8CB File Offset: 0x00018ACB
	internal static HandleRef swigRelease(FinalizeSteamSubPurchaseError obj)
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

	// Token: 0x06000831 RID: 2097 RVA: 0x0001A904 File Offset: 0x00018B04
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_FinalizeSteamSubPurchaseError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000832 RID: 2098 RVA: 0x0001A984 File Offset: 0x00018B84
	public FinalizeSteamSubPurchaseError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_FinalizeSteamSubPurchaseError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000833 RID: 2099 RVA: 0x0001A9A4 File Offset: 0x00018BA4
	public FinalizeSteamSubPurchaseError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_FinalizeSteamSubPurchaseError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000834 RID: 2100 RVA: 0x0001A9C2 File Offset: 0x00018BC2
	public FinalizeSteamSubPurchaseError(string message, int statusCode) : this(MothershipApiPINVOKE.new_FinalizeSteamSubPurchaseError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400019F RID: 415
	private HandleRef swigCPtr;
}
