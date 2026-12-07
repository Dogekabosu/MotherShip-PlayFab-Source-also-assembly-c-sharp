using System;
using System.Runtime.InteropServices;

// Token: 0x020000A6 RID: 166
public class FinalizeApplePurchaseError : MothershipError
{
	// Token: 0x060007D4 RID: 2004 RVA: 0x00019664 File Offset: 0x00017864
	internal FinalizeApplePurchaseError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.FinalizeApplePurchaseError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060007D5 RID: 2005 RVA: 0x00019680 File Offset: 0x00017880
	internal static HandleRef getCPtr(FinalizeApplePurchaseError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060007D6 RID: 2006 RVA: 0x00019697 File Offset: 0x00017897
	internal static HandleRef swigRelease(FinalizeApplePurchaseError obj)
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

	// Token: 0x060007D7 RID: 2007 RVA: 0x000196D0 File Offset: 0x000178D0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_FinalizeApplePurchaseError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060007D8 RID: 2008 RVA: 0x00019750 File Offset: 0x00017950
	public FinalizeApplePurchaseError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_FinalizeApplePurchaseError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060007D9 RID: 2009 RVA: 0x00019770 File Offset: 0x00017970
	public FinalizeApplePurchaseError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_FinalizeApplePurchaseError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060007DA RID: 2010 RVA: 0x0001978E File Offset: 0x0001798E
	public FinalizeApplePurchaseError(string message, int statusCode) : this(MothershipApiPINVOKE.new_FinalizeApplePurchaseError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400018E RID: 398
	private HandleRef swigCPtr;
}
