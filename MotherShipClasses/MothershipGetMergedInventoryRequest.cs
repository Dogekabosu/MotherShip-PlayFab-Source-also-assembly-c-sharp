using System;
using System.Runtime.InteropServices;

// Token: 0x0200019A RID: 410
public class MothershipGetMergedInventoryRequest : MothershipRequestShared
{
	// Token: 0x0600307D RID: 12413 RVA: 0x0003F4C3 File Offset: 0x0003D6C3
	internal MothershipGetMergedInventoryRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipGetMergedInventoryRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600307E RID: 12414 RVA: 0x0003F4DF File Offset: 0x0003D6DF
	internal static HandleRef getCPtr(MothershipGetMergedInventoryRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600307F RID: 12415 RVA: 0x0003F4F6 File Offset: 0x0003D6F6
	internal static HandleRef swigRelease(MothershipGetMergedInventoryRequest obj)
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

	// Token: 0x06003080 RID: 12416 RVA: 0x0003F530 File Offset: 0x0003D730
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipGetMergedInventoryRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000314 RID: 788
	// (get) Token: 0x06003082 RID: 12418 RVA: 0x0003F5CB File Offset: 0x0003D7CB
	// (set) Token: 0x06003081 RID: 12417 RVA: 0x0003F5B0 File Offset: 0x0003D7B0
	public string user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipGetMergedInventoryRequest_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipGetMergedInventoryRequest_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000315 RID: 789
	// (get) Token: 0x06003084 RID: 12420 RVA: 0x0003F600 File Offset: 0x0003D800
	// (set) Token: 0x06003083 RID: 12419 RVA: 0x0003F5E5 File Offset: 0x0003D7E5
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipGetMergedInventoryRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipGetMergedInventoryRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000316 RID: 790
	// (get) Token: 0x06003086 RID: 12422 RVA: 0x0003F635 File Offset: 0x0003D835
	// (set) Token: 0x06003085 RID: 12421 RVA: 0x0003F61A File Offset: 0x0003D81A
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipGetMergedInventoryRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipGetMergedInventoryRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003087 RID: 12423 RVA: 0x0003F64F File Offset: 0x0003D84F
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.MothershipGetMergedInventoryRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003088 RID: 12424 RVA: 0x0003F66F File Offset: 0x0003D86F
	public MothershipGetMergedInventoryRequest() : this(MothershipApiPINVOKE.new_MothershipGetMergedInventoryRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003A7 RID: 935
	private HandleRef swigCPtr;
}
