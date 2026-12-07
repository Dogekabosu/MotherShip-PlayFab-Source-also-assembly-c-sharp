using System;
using System.Runtime.InteropServices;

// Token: 0x0200010E RID: 270
public class InitSteamPurchaseError : MothershipError
{
	// Token: 0x06000C60 RID: 3168 RVA: 0x000279E8 File Offset: 0x00025BE8
	internal InitSteamPurchaseError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.InitSteamPurchaseError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000C61 RID: 3169 RVA: 0x00027A04 File Offset: 0x00025C04
	internal static HandleRef getCPtr(InitSteamPurchaseError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000C62 RID: 3170 RVA: 0x00027A1B File Offset: 0x00025C1B
	internal static HandleRef swigRelease(InitSteamPurchaseError obj)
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

	// Token: 0x06000C63 RID: 3171 RVA: 0x00027A54 File Offset: 0x00025C54
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_InitSteamPurchaseError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000C64 RID: 3172 RVA: 0x00027AD4 File Offset: 0x00025CD4
	public InitSteamPurchaseError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_InitSteamPurchaseError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C65 RID: 3173 RVA: 0x00027AF4 File Offset: 0x00025CF4
	public InitSteamPurchaseError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_InitSteamPurchaseError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C66 RID: 3174 RVA: 0x00027B12 File Offset: 0x00025D12
	public InitSteamPurchaseError(string message, int statusCode) : this(MothershipApiPINVOKE.new_InitSteamPurchaseError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400027F RID: 639
	private HandleRef swigCPtr;
}
