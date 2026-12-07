using System;
using System.Runtime.InteropServices;

// Token: 0x02000198 RID: 408
public class MothershipGetLastTransactionResponse : MothershipResponse
{
	// Token: 0x06003066 RID: 12390 RVA: 0x0003F10C File Offset: 0x0003D30C
	internal MothershipGetLastTransactionResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipGetLastTransactionResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003067 RID: 12391 RVA: 0x0003F128 File Offset: 0x0003D328
	internal static HandleRef getCPtr(MothershipGetLastTransactionResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003068 RID: 12392 RVA: 0x0003F13F File Offset: 0x0003D33F
	internal static HandleRef swigRelease(MothershipGetLastTransactionResponse obj)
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

	// Token: 0x06003069 RID: 12393 RVA: 0x0003F178 File Offset: 0x0003D378
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipGetLastTransactionResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700030F RID: 783
	// (get) Token: 0x0600306B RID: 12395 RVA: 0x0003F218 File Offset: 0x0003D418
	// (set) Token: 0x0600306A RID: 12394 RVA: 0x0003F1F8 File Offset: 0x0003D3F8
	public UserLedgerEntryVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipGetLastTransactionResponse_Results_get(this.swigCPtr);
			UserLedgerEntryVector result = (intPtr == IntPtr.Zero) ? null : new UserLedgerEntryVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipGetLastTransactionResponse_Results_set(this.swigCPtr, UserLedgerEntryVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600306C RID: 12396 RVA: 0x0003F255 File Offset: 0x0003D455
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipGetLastTransactionResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600306D RID: 12397 RVA: 0x0003F270 File Offset: 0x0003D470
	public static MothershipGetLastTransactionResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.MothershipGetLastTransactionResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		MothershipGetLastTransactionResponse result = (intPtr == IntPtr.Zero) ? null : new MothershipGetLastTransactionResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600306E RID: 12398 RVA: 0x0003F2AD File Offset: 0x0003D4AD
	public MothershipGetLastTransactionResponse() : this(MothershipApiPINVOKE.new_MothershipGetLastTransactionResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003A5 RID: 933
	private HandleRef swigCPtr;
}
