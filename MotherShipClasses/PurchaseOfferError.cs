using System;
using System.Runtime.InteropServices;

// Token: 0x020001F6 RID: 502
public class PurchaseOfferError : MothershipError
{
	// Token: 0x0600381E RID: 14366 RVA: 0x00051753 File Offset: 0x0004F953
	internal PurchaseOfferError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.PurchaseOfferError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600381F RID: 14367 RVA: 0x0005176F File Offset: 0x0004F96F
	internal static HandleRef getCPtr(PurchaseOfferError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003820 RID: 14368 RVA: 0x00051786 File Offset: 0x0004F986
	internal static HandleRef swigRelease(PurchaseOfferError obj)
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

	// Token: 0x06003821 RID: 14369 RVA: 0x000517C0 File Offset: 0x0004F9C0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PurchaseOfferError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003822 RID: 14370 RVA: 0x00051840 File Offset: 0x0004FA40
	public PurchaseOfferError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_PurchaseOfferError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003823 RID: 14371 RVA: 0x00051860 File Offset: 0x0004FA60
	public PurchaseOfferError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_PurchaseOfferError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003824 RID: 14372 RVA: 0x0005187E File Offset: 0x0004FA7E
	public PurchaseOfferError(string message, int statusCode) : this(MothershipApiPINVOKE.new_PurchaseOfferError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000486 RID: 1158
	private HandleRef swigCPtr;
}
