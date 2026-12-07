using System;
using System.Runtime.InteropServices;

// Token: 0x020000AE RID: 174
public class FinalizeSteamPurchaseError : MothershipError
{
	// Token: 0x06000816 RID: 2070 RVA: 0x0001A434 File Offset: 0x00018634
	internal FinalizeSteamPurchaseError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.FinalizeSteamPurchaseError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000817 RID: 2071 RVA: 0x0001A450 File Offset: 0x00018650
	internal static HandleRef getCPtr(FinalizeSteamPurchaseError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000818 RID: 2072 RVA: 0x0001A467 File Offset: 0x00018667
	internal static HandleRef swigRelease(FinalizeSteamPurchaseError obj)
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

	// Token: 0x06000819 RID: 2073 RVA: 0x0001A4A0 File Offset: 0x000186A0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_FinalizeSteamPurchaseError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600081A RID: 2074 RVA: 0x0001A520 File Offset: 0x00018720
	public FinalizeSteamPurchaseError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_FinalizeSteamPurchaseError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600081B RID: 2075 RVA: 0x0001A540 File Offset: 0x00018740
	public FinalizeSteamPurchaseError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_FinalizeSteamPurchaseError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600081C RID: 2076 RVA: 0x0001A55E File Offset: 0x0001875E
	public FinalizeSteamPurchaseError(string message, int statusCode) : this(MothershipApiPINVOKE.new_FinalizeSteamPurchaseError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400019C RID: 412
	private HandleRef swigCPtr;
}
