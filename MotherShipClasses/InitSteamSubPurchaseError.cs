using System;
using System.Runtime.InteropServices;

// Token: 0x02000111 RID: 273
public class InitSteamSubPurchaseError : MothershipError
{
	// Token: 0x06000C7E RID: 3198 RVA: 0x00027EBE File Offset: 0x000260BE
	internal InitSteamSubPurchaseError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.InitSteamSubPurchaseError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000C7F RID: 3199 RVA: 0x00027EDA File Offset: 0x000260DA
	internal static HandleRef getCPtr(InitSteamSubPurchaseError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000C80 RID: 3200 RVA: 0x00027EF1 File Offset: 0x000260F1
	internal static HandleRef swigRelease(InitSteamSubPurchaseError obj)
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

	// Token: 0x06000C81 RID: 3201 RVA: 0x00027F28 File Offset: 0x00026128
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_InitSteamSubPurchaseError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000C82 RID: 3202 RVA: 0x00027FA8 File Offset: 0x000261A8
	public InitSteamSubPurchaseError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_InitSteamSubPurchaseError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C83 RID: 3203 RVA: 0x00027FC8 File Offset: 0x000261C8
	public InitSteamSubPurchaseError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_InitSteamSubPurchaseError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C84 RID: 3204 RVA: 0x00027FE6 File Offset: 0x000261E6
	public InitSteamSubPurchaseError(string message, int statusCode) : this(MothershipApiPINVOKE.new_InitSteamSubPurchaseError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000282 RID: 642
	private HandleRef swigCPtr;
}
