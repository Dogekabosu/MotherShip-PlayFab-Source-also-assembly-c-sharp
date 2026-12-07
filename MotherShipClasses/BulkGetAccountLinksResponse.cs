using System;
using System.Runtime.InteropServices;

// Token: 0x02000020 RID: 32
public class BulkGetAccountLinksResponse : MothershipResponse
{
	// Token: 0x060001F6 RID: 502 RVA: 0x00007584 File Offset: 0x00005784
	internal BulkGetAccountLinksResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.BulkGetAccountLinksResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x000075A0 File Offset: 0x000057A0
	internal static HandleRef getCPtr(BulkGetAccountLinksResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x000075B7 File Offset: 0x000057B7
	internal static HandleRef swigRelease(BulkGetAccountLinksResponse obj)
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

	// Token: 0x060001F9 RID: 505 RVA: 0x000075F0 File Offset: 0x000057F0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_BulkGetAccountLinksResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060001FA RID: 506 RVA: 0x00007670 File Offset: 0x00005870
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.BulkGetAccountLinksResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060001FB RID: 507 RVA: 0x0000768C File Offset: 0x0000588C
	public static BulkGetAccountLinksResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.BulkGetAccountLinksResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		BulkGetAccountLinksResponse result = (intPtr == IntPtr.Zero) ? null : new BulkGetAccountLinksResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x060001FD RID: 509 RVA: 0x000076EC File Offset: 0x000058EC
	// (set) Token: 0x060001FC RID: 508 RVA: 0x000076C9 File Offset: 0x000058C9
	public AccountLinksVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.BulkGetAccountLinksResponse_Results_get(this.swigCPtr);
			AccountLinksVector result = (intPtr == IntPtr.Zero) ? null : new AccountLinksVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.BulkGetAccountLinksResponse_Results_set(this.swigCPtr, AccountLinksVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060001FE RID: 510 RVA: 0x00007729 File Offset: 0x00005929
	public BulkGetAccountLinksResponse() : this(MothershipApiPINVOKE.new_BulkGetAccountLinksResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400004D RID: 77
	private HandleRef swigCPtr;
}
