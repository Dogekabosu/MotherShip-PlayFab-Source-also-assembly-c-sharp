using System;
using System.Runtime.InteropServices;

// Token: 0x0200011F RID: 287
public class ListBansBulkRequest : MothershipRequest
{
	// Token: 0x06000D71 RID: 3441 RVA: 0x0002A6C0 File Offset: 0x000288C0
	internal ListBansBulkRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListBansBulkRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000D72 RID: 3442 RVA: 0x0002A6DC File Offset: 0x000288DC
	internal static HandleRef getCPtr(ListBansBulkRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000D73 RID: 3443 RVA: 0x0002A6F3 File Offset: 0x000288F3
	internal static HandleRef swigRelease(ListBansBulkRequest obj)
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

	// Token: 0x06000D74 RID: 3444 RVA: 0x0002A72C File Offset: 0x0002892C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListBansBulkRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000D75 RID: 3445 RVA: 0x0002A7AC File Offset: 0x000289AC
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListBansBulkRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170001E1 RID: 481
	// (get) Token: 0x06000D77 RID: 3447 RVA: 0x0002A7E7 File Offset: 0x000289E7
	// (set) Token: 0x06000D76 RID: 3446 RVA: 0x0002A7CC File Offset: 0x000289CC
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ListBansBulkRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListBansBulkRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001E2 RID: 482
	// (get) Token: 0x06000D79 RID: 3449 RVA: 0x0002A81C File Offset: 0x00028A1C
	// (set) Token: 0x06000D78 RID: 3448 RVA: 0x0002A801 File Offset: 0x00028A01
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ListBansBulkRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListBansBulkRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001E3 RID: 483
	// (get) Token: 0x06000D7B RID: 3451 RVA: 0x0002A858 File Offset: 0x00028A58
	// (set) Token: 0x06000D7A RID: 3450 RVA: 0x0002A836 File Offset: 0x00028A36
	public StringVector player_ids
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListBansBulkRequest_player_ids_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListBansBulkRequest_player_ids_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001E4 RID: 484
	// (get) Token: 0x06000D7D RID: 3453 RVA: 0x0002A8B0 File Offset: 0x00028AB0
	// (set) Token: 0x06000D7C RID: 3452 RVA: 0x0002A895 File Offset: 0x00028A95
	public int category
	{
		get
		{
			int result = MothershipApiPINVOKE.ListBansBulkRequest_category_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListBansBulkRequest_category_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001E5 RID: 485
	// (get) Token: 0x06000D7F RID: 3455 RVA: 0x0002A8E5 File Offset: 0x00028AE5
	// (set) Token: 0x06000D7E RID: 3454 RVA: 0x0002A8CA File Offset: 0x00028ACA
	public bool include_expired
	{
		get
		{
			bool result = MothershipApiPINVOKE.ListBansBulkRequest_include_expired_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListBansBulkRequest_include_expired_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000D80 RID: 3456 RVA: 0x0002A8FF File Offset: 0x00028AFF
	public ListBansBulkRequest() : this(MothershipApiPINVOKE.new_ListBansBulkRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002A6 RID: 678
	private HandleRef swigCPtr;
}
