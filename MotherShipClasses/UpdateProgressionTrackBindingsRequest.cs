using System;
using System.Runtime.InteropServices;

// Token: 0x02000298 RID: 664
public class UpdateProgressionTrackBindingsRequest : MothershipRequest
{
	// Token: 0x060040AC RID: 16556 RVA: 0x00069290 File Offset: 0x00067490
	internal UpdateProgressionTrackBindingsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateProgressionTrackBindingsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060040AD RID: 16557 RVA: 0x000692AC File Offset: 0x000674AC
	internal static HandleRef getCPtr(UpdateProgressionTrackBindingsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060040AE RID: 16558 RVA: 0x000692C3 File Offset: 0x000674C3
	internal static HandleRef swigRelease(UpdateProgressionTrackBindingsRequest obj)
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

	// Token: 0x060040AF RID: 16559 RVA: 0x000692FC File Offset: 0x000674FC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateProgressionTrackBindingsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060040B0 RID: 16560 RVA: 0x0006937C File Offset: 0x0006757C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateProgressionTrackBindingsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005E6 RID: 1510
	// (get) Token: 0x060040B2 RID: 16562 RVA: 0x000693B7 File Offset: 0x000675B7
	// (set) Token: 0x060040B1 RID: 16561 RVA: 0x0006939C File Offset: 0x0006759C
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTrackBindingsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTrackBindingsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005E7 RID: 1511
	// (get) Token: 0x060040B4 RID: 16564 RVA: 0x000693EC File Offset: 0x000675EC
	// (set) Token: 0x060040B3 RID: 16563 RVA: 0x000693D1 File Offset: 0x000675D1
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTrackBindingsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTrackBindingsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005E8 RID: 1512
	// (get) Token: 0x060040B6 RID: 16566 RVA: 0x00069421 File Offset: 0x00067621
	// (set) Token: 0x060040B5 RID: 16565 RVA: 0x00069406 File Offset: 0x00067606
	public string deploymentId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTrackBindingsRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTrackBindingsRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005E9 RID: 1513
	// (get) Token: 0x060040B8 RID: 16568 RVA: 0x00069456 File Offset: 0x00067656
	// (set) Token: 0x060040B7 RID: 16567 RVA: 0x0006943B File Offset: 0x0006763B
	public string trackId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTrackBindingsRequest_trackId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTrackBindingsRequest_trackId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005EA RID: 1514
	// (get) Token: 0x060040BA RID: 16570 RVA: 0x0006948B File Offset: 0x0006768B
	// (set) Token: 0x060040B9 RID: 16569 RVA: 0x00069470 File Offset: 0x00067670
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTrackBindingsRequest_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTrackBindingsRequest_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005EB RID: 1515
	// (get) Token: 0x060040BC RID: 16572 RVA: 0x000694C0 File Offset: 0x000676C0
	// (set) Token: 0x060040BB RID: 16571 RVA: 0x000694A5 File Offset: 0x000676A5
	public bool visible
	{
		get
		{
			bool result = MothershipApiPINVOKE.UpdateProgressionTrackBindingsRequest_visible_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTrackBindingsRequest_visible_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060040BD RID: 16573 RVA: 0x000694DA File Offset: 0x000676DA
	public UpdateProgressionTrackBindingsRequest() : this(MothershipApiPINVOKE.new_UpdateProgressionTrackBindingsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005BD RID: 1469
	private HandleRef swigCPtr;
}
