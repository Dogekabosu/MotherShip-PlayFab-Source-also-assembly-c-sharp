using System;
using System.Runtime.InteropServices;

// Token: 0x020000B0 RID: 176
public class FinalizeSteamPurchaseResponse : MothershipResponse
{
	// Token: 0x06000825 RID: 2085 RVA: 0x0001A6D8 File Offset: 0x000188D8
	internal FinalizeSteamPurchaseResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.FinalizeSteamPurchaseResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000826 RID: 2086 RVA: 0x0001A6F4 File Offset: 0x000188F4
	internal static HandleRef getCPtr(FinalizeSteamPurchaseResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000827 RID: 2087 RVA: 0x0001A70B File Offset: 0x0001890B
	internal static HandleRef swigRelease(FinalizeSteamPurchaseResponse obj)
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

	// Token: 0x06000828 RID: 2088 RVA: 0x0001A744 File Offset: 0x00018944
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_FinalizeSteamPurchaseResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000829 RID: 2089 RVA: 0x0001A7C4 File Offset: 0x000189C4
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.FinalizeSteamPurchaseResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600082A RID: 2090 RVA: 0x0001A7E0 File Offset: 0x000189E0
	public static FinalizeSteamPurchaseResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.FinalizeSteamPurchaseResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		FinalizeSteamPurchaseResponse result = (intPtr == IntPtr.Zero) ? null : new FinalizeSteamPurchaseResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x0600082C RID: 2092 RVA: 0x0001A840 File Offset: 0x00018A40
	// (set) Token: 0x0600082B RID: 2091 RVA: 0x0001A81D File Offset: 0x00018A1D
	public PurchaseResultsVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.FinalizeSteamPurchaseResponse_Results_get(this.swigCPtr);
			PurchaseResultsVector result = (intPtr == IntPtr.Zero) ? null : new PurchaseResultsVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.FinalizeSteamPurchaseResponse_Results_set(this.swigCPtr, PurchaseResultsVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600082D RID: 2093 RVA: 0x0001A87D File Offset: 0x00018A7D
	public FinalizeSteamPurchaseResponse() : this(MothershipApiPINVOKE.new_FinalizeSteamPurchaseResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400019E RID: 414
	private HandleRef swigCPtr;
}
