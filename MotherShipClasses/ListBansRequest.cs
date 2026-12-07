using System;
using System.Runtime.InteropServices;

// Token: 0x02000121 RID: 289
public class ListBansRequest : MothershipRequest
{
	// Token: 0x06000D8A RID: 3466 RVA: 0x0002AB9C File Offset: 0x00028D9C
	internal ListBansRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListBansRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000D8B RID: 3467 RVA: 0x0002ABB8 File Offset: 0x00028DB8
	internal static HandleRef getCPtr(ListBansRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000D8C RID: 3468 RVA: 0x0002ABCF File Offset: 0x00028DCF
	internal static HandleRef swigRelease(ListBansRequest obj)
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

	// Token: 0x06000D8D RID: 3469 RVA: 0x0002AC08 File Offset: 0x00028E08
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListBansRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000D8E RID: 3470 RVA: 0x0002AC88 File Offset: 0x00028E88
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListBansRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170001E6 RID: 486
	// (get) Token: 0x06000D90 RID: 3472 RVA: 0x0002ACC3 File Offset: 0x00028EC3
	// (set) Token: 0x06000D8F RID: 3471 RVA: 0x0002ACA8 File Offset: 0x00028EA8
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ListBansRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListBansRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001E7 RID: 487
	// (get) Token: 0x06000D92 RID: 3474 RVA: 0x0002ACF8 File Offset: 0x00028EF8
	// (set) Token: 0x06000D91 RID: 3473 RVA: 0x0002ACDD File Offset: 0x00028EDD
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ListBansRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListBansRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001E8 RID: 488
	// (get) Token: 0x06000D94 RID: 3476 RVA: 0x0002AD2D File Offset: 0x00028F2D
	// (set) Token: 0x06000D93 RID: 3475 RVA: 0x0002AD12 File Offset: 0x00028F12
	public string player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ListBansRequest_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListBansRequest_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001E9 RID: 489
	// (get) Token: 0x06000D96 RID: 3478 RVA: 0x0002AD62 File Offset: 0x00028F62
	// (set) Token: 0x06000D95 RID: 3477 RVA: 0x0002AD47 File Offset: 0x00028F47
	public int category
	{
		get
		{
			int result = MothershipApiPINVOKE.ListBansRequest_category_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListBansRequest_category_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001EA RID: 490
	// (get) Token: 0x06000D98 RID: 3480 RVA: 0x0002AD97 File Offset: 0x00028F97
	// (set) Token: 0x06000D97 RID: 3479 RVA: 0x0002AD7C File Offset: 0x00028F7C
	public bool include_expired
	{
		get
		{
			bool result = MothershipApiPINVOKE.ListBansRequest_include_expired_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListBansRequest_include_expired_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000D99 RID: 3481 RVA: 0x0002ADB1 File Offset: 0x00028FB1
	public ListBansRequest() : this(MothershipApiPINVOKE.new_ListBansRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002AB RID: 683
	private HandleRef swigCPtr;
}
