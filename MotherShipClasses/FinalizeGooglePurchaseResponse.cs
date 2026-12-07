using System;
using System.Runtime.InteropServices;

// Token: 0x020000AC RID: 172
public class FinalizeGooglePurchaseResponse : MothershipResponse
{
	// Token: 0x06000804 RID: 2052 RVA: 0x00019FF0 File Offset: 0x000181F0
	internal FinalizeGooglePurchaseResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.FinalizeGooglePurchaseResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000805 RID: 2053 RVA: 0x0001A00C File Offset: 0x0001820C
	internal static HandleRef getCPtr(FinalizeGooglePurchaseResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000806 RID: 2054 RVA: 0x0001A023 File Offset: 0x00018223
	internal static HandleRef swigRelease(FinalizeGooglePurchaseResponse obj)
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

	// Token: 0x06000807 RID: 2055 RVA: 0x0001A05C File Offset: 0x0001825C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_FinalizeGooglePurchaseResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x0001A0DC File Offset: 0x000182DC
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.FinalizeGooglePurchaseResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x0001A0F8 File Offset: 0x000182F8
	public static FinalizeGooglePurchaseResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.FinalizeGooglePurchaseResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		FinalizeGooglePurchaseResponse result = (intPtr == IntPtr.Zero) ? null : new FinalizeGooglePurchaseResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000131 RID: 305
	// (get) Token: 0x0600080B RID: 2059 RVA: 0x0001A158 File Offset: 0x00018358
	// (set) Token: 0x0600080A RID: 2058 RVA: 0x0001A135 File Offset: 0x00018335
	public PurchaseResultsVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.FinalizeGooglePurchaseResponse_Results_get(this.swigCPtr);
			PurchaseResultsVector result = (intPtr == IntPtr.Zero) ? null : new PurchaseResultsVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.FinalizeGooglePurchaseResponse_Results_set(this.swigCPtr, PurchaseResultsVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x0001A195 File Offset: 0x00018395
	public FinalizeGooglePurchaseResponse() : this(MothershipApiPINVOKE.new_FinalizeGooglePurchaseResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000197 RID: 407
	private HandleRef swigCPtr;
}
