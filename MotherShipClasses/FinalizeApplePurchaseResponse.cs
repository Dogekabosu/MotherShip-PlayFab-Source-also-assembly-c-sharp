using System;
using System.Runtime.InteropServices;

// Token: 0x020000A8 RID: 168
public class FinalizeApplePurchaseResponse : MothershipResponse
{
	// Token: 0x060007E3 RID: 2019 RVA: 0x00019908 File Offset: 0x00017B08
	internal FinalizeApplePurchaseResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.FinalizeApplePurchaseResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060007E4 RID: 2020 RVA: 0x00019924 File Offset: 0x00017B24
	internal static HandleRef getCPtr(FinalizeApplePurchaseResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060007E5 RID: 2021 RVA: 0x0001993B File Offset: 0x00017B3B
	internal static HandleRef swigRelease(FinalizeApplePurchaseResponse obj)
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

	// Token: 0x060007E6 RID: 2022 RVA: 0x00019974 File Offset: 0x00017B74
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_FinalizeApplePurchaseResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060007E7 RID: 2023 RVA: 0x000199F4 File Offset: 0x00017BF4
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.FinalizeApplePurchaseResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060007E8 RID: 2024 RVA: 0x00019A10 File Offset: 0x00017C10
	public static FinalizeApplePurchaseResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.FinalizeApplePurchaseResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		FinalizeApplePurchaseResponse result = (intPtr == IntPtr.Zero) ? null : new FinalizeApplePurchaseResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700012F RID: 303
	// (get) Token: 0x060007EA RID: 2026 RVA: 0x00019A70 File Offset: 0x00017C70
	// (set) Token: 0x060007E9 RID: 2025 RVA: 0x00019A4D File Offset: 0x00017C4D
	public PurchaseResultsVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.FinalizeApplePurchaseResponse_Results_get(this.swigCPtr);
			PurchaseResultsVector result = (intPtr == IntPtr.Zero) ? null : new PurchaseResultsVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.FinalizeApplePurchaseResponse_Results_set(this.swigCPtr, PurchaseResultsVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x00019AAD File Offset: 0x00017CAD
	public FinalizeApplePurchaseResponse() : this(MothershipApiPINVOKE.new_FinalizeApplePurchaseResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000190 RID: 400
	private HandleRef swigCPtr;
}
