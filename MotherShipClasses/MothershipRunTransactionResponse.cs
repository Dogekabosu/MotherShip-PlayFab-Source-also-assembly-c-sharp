using System;
using System.Runtime.InteropServices;

// Token: 0x020001BB RID: 443
public class MothershipRunTransactionResponse : MothershipResponse
{
	// Token: 0x06003290 RID: 12944 RVA: 0x000443FD File Offset: 0x000425FD
	internal MothershipRunTransactionResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipRunTransactionResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003291 RID: 12945 RVA: 0x00044419 File Offset: 0x00042619
	internal static HandleRef getCPtr(MothershipRunTransactionResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003292 RID: 12946 RVA: 0x00044430 File Offset: 0x00042630
	internal static HandleRef swigRelease(MothershipRunTransactionResponse obj)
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

	// Token: 0x06003293 RID: 12947 RVA: 0x00044468 File Offset: 0x00042668
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipRunTransactionResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003294 RID: 12948 RVA: 0x000444E8 File Offset: 0x000426E8
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipRunTransactionResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003295 RID: 12949 RVA: 0x00044504 File Offset: 0x00042704
	public static MothershipRunTransactionResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.MothershipRunTransactionResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		MothershipRunTransactionResponse result = (intPtr == IntPtr.Zero) ? null : new MothershipRunTransactionResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700039D RID: 925
	// (get) Token: 0x06003297 RID: 12951 RVA: 0x00044564 File Offset: 0x00042764
	// (set) Token: 0x06003296 RID: 12950 RVA: 0x00044541 File Offset: 0x00042741
	public PurchaseResultsVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipRunTransactionResponse_Results_get(this.swigCPtr);
			PurchaseResultsVector result = (intPtr == IntPtr.Zero) ? null : new PurchaseResultsVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRunTransactionResponse_Results_set(this.swigCPtr, PurchaseResultsVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003298 RID: 12952 RVA: 0x000445A1 File Offset: 0x000427A1
	public MothershipRunTransactionResponse() : this(MothershipApiPINVOKE.new_MothershipRunTransactionResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003F6 RID: 1014
	private HandleRef swigCPtr;
}
