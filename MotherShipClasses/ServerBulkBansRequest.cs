using System;
using System.Runtime.InteropServices;

// Token: 0x02000217 RID: 535
public class ServerBulkBansRequest : MothershipRequest
{
	// Token: 0x060039A1 RID: 14753 RVA: 0x000560F8 File Offset: 0x000542F8
	internal ServerBulkBansRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerBulkBansRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060039A2 RID: 14754 RVA: 0x00056114 File Offset: 0x00054314
	internal static HandleRef getCPtr(ServerBulkBansRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060039A3 RID: 14755 RVA: 0x0005612B File Offset: 0x0005432B
	internal static HandleRef swigRelease(ServerBulkBansRequest obj)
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

	// Token: 0x060039A4 RID: 14756 RVA: 0x00056164 File Offset: 0x00054364
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerBulkBansRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060039A5 RID: 14757 RVA: 0x000561E4 File Offset: 0x000543E4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ServerBulkBansRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170004D3 RID: 1235
	// (get) Token: 0x060039A7 RID: 14759 RVA: 0x00056224 File Offset: 0x00054424
	// (set) Token: 0x060039A6 RID: 14758 RVA: 0x00056204 File Offset: 0x00054404
	public StringVector player_ids
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ServerBulkBansRequest_player_ids_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerBulkBansRequest_player_ids_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004D4 RID: 1236
	// (get) Token: 0x060039A9 RID: 14761 RVA: 0x0005627C File Offset: 0x0005447C
	// (set) Token: 0x060039A8 RID: 14760 RVA: 0x00056261 File Offset: 0x00054461
	public int category
	{
		get
		{
			int result = MothershipApiPINVOKE.ServerBulkBansRequest_category_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerBulkBansRequest_category_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004D5 RID: 1237
	// (get) Token: 0x060039AB RID: 14763 RVA: 0x000562B1 File Offset: 0x000544B1
	// (set) Token: 0x060039AA RID: 14762 RVA: 0x00056296 File Offset: 0x00054496
	public bool include_expired
	{
		get
		{
			bool result = MothershipApiPINVOKE.ServerBulkBansRequest_include_expired_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerBulkBansRequest_include_expired_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060039AC RID: 14764 RVA: 0x000562CB File Offset: 0x000544CB
	public ServerBulkBansRequest() : this(MothershipApiPINVOKE.new_ServerBulkBansRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004CE RID: 1230
	private HandleRef swigCPtr;
}
