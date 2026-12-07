using System;
using System.Runtime.InteropServices;

// Token: 0x020000AA RID: 170
public class FinalizeGooglePurchaseError : MothershipError
{
	// Token: 0x060007F5 RID: 2037 RVA: 0x00019D4C File Offset: 0x00017F4C
	internal FinalizeGooglePurchaseError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.FinalizeGooglePurchaseError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060007F6 RID: 2038 RVA: 0x00019D68 File Offset: 0x00017F68
	internal static HandleRef getCPtr(FinalizeGooglePurchaseError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060007F7 RID: 2039 RVA: 0x00019D7F File Offset: 0x00017F7F
	internal static HandleRef swigRelease(FinalizeGooglePurchaseError obj)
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

	// Token: 0x060007F8 RID: 2040 RVA: 0x00019DB8 File Offset: 0x00017FB8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_FinalizeGooglePurchaseError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060007F9 RID: 2041 RVA: 0x00019E38 File Offset: 0x00018038
	public FinalizeGooglePurchaseError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_FinalizeGooglePurchaseError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060007FA RID: 2042 RVA: 0x00019E58 File Offset: 0x00018058
	public FinalizeGooglePurchaseError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_FinalizeGooglePurchaseError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060007FB RID: 2043 RVA: 0x00019E76 File Offset: 0x00018076
	public FinalizeGooglePurchaseError(string message, int statusCode) : this(MothershipApiPINVOKE.new_FinalizeGooglePurchaseError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000195 RID: 405
	private HandleRef swigCPtr;
}
