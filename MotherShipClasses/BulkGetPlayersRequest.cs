using System;
using System.Runtime.InteropServices;

// Token: 0x02000023 RID: 35
public class BulkGetPlayersRequest : MothershipRequest
{
	// Token: 0x0600020F RID: 527 RVA: 0x00007B0F File Offset: 0x00005D0F
	internal BulkGetPlayersRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.BulkGetPlayersRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00007B2B File Offset: 0x00005D2B
	internal static HandleRef getCPtr(BulkGetPlayersRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000211 RID: 529 RVA: 0x00007B42 File Offset: 0x00005D42
	internal static HandleRef swigRelease(BulkGetPlayersRequest obj)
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

	// Token: 0x06000212 RID: 530 RVA: 0x00007B7C File Offset: 0x00005D7C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_BulkGetPlayersRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000048 RID: 72
	// (get) Token: 0x06000214 RID: 532 RVA: 0x00007C1C File Offset: 0x00005E1C
	// (set) Token: 0x06000213 RID: 531 RVA: 0x00007BFC File Offset: 0x00005DFC
	public PlayerLookupVector Lookups
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.BulkGetPlayersRequest_Lookups_get(this.swigCPtr);
			PlayerLookupVector result = (intPtr == IntPtr.Zero) ? null : new PlayerLookupVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.BulkGetPlayersRequest_Lookups_set(this.swigCPtr, PlayerLookupVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000215 RID: 533 RVA: 0x00007C59 File Offset: 0x00005E59
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.BulkGetPlayersRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000216 RID: 534 RVA: 0x00007C79 File Offset: 0x00005E79
	public BulkGetPlayersRequest() : this(MothershipApiPINVOKE.new_BulkGetPlayersRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000053 RID: 83
	private HandleRef swigCPtr;
}
