using System;
using System.Runtime.InteropServices;

// Token: 0x020000D5 RID: 213
public class GetPlayerMutesRequest : MothershipRequest
{
	// Token: 0x060009B9 RID: 2489 RVA: 0x0001F57C File Offset: 0x0001D77C
	internal GetPlayerMutesRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetPlayerMutesRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060009BA RID: 2490 RVA: 0x0001F598 File Offset: 0x0001D798
	internal static HandleRef getCPtr(GetPlayerMutesRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060009BB RID: 2491 RVA: 0x0001F5AF File Offset: 0x0001D7AF
	internal static HandleRef swigRelease(GetPlayerMutesRequest obj)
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

	// Token: 0x060009BC RID: 2492 RVA: 0x0001F5E8 File Offset: 0x0001D7E8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetPlayerMutesRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060009BD RID: 2493 RVA: 0x0001F668 File Offset: 0x0001D868
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetPlayerMutesRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x060009BF RID: 2495 RVA: 0x0001F6A3 File Offset: 0x0001D8A3
	// (set) Token: 0x060009BE RID: 2494 RVA: 0x0001F688 File Offset: 0x0001D888
	public string title_id
	{
		get
		{
			string playerMutesRequest_title_id_get = MothershipApiPINVOKE.GetPlayerMutesRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return playerMutesRequest_title_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetPlayerMutesRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x060009C1 RID: 2497 RVA: 0x0001F6D8 File Offset: 0x0001D8D8
	// (set) Token: 0x060009C0 RID: 2496 RVA: 0x0001F6BD File Offset: 0x0001D8BD
	public string env_id
	{
		get
		{
			string playerMutesRequest_env_id_get = MothershipApiPINVOKE.GetPlayerMutesRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return playerMutesRequest_env_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetPlayerMutesRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x060009C3 RID: 2499 RVA: 0x0001F70D File Offset: 0x0001D90D
	// (set) Token: 0x060009C2 RID: 2498 RVA: 0x0001F6F2 File Offset: 0x0001D8F2
	public string player_id
	{
		get
		{
			string playerMutesRequest_player_id_get = MothershipApiPINVOKE.GetPlayerMutesRequest_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return playerMutesRequest_player_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetPlayerMutesRequest_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x060009C5 RID: 2501 RVA: 0x0001F742 File Offset: 0x0001D942
	// (set) Token: 0x060009C4 RID: 2500 RVA: 0x0001F727 File Offset: 0x0001D927
	public bool include_expired
	{
		get
		{
			bool playerMutesRequest_include_expired_get = MothershipApiPINVOKE.GetPlayerMutesRequest_include_expired_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return playerMutesRequest_include_expired_get;
		}
		set
		{
			MothershipApiPINVOKE.GetPlayerMutesRequest_include_expired_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060009C6 RID: 2502 RVA: 0x0001F75C File Offset: 0x0001D95C
	public GetPlayerMutesRequest() : this(MothershipApiPINVOKE.new_GetPlayerMutesRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001FB RID: 507
	private HandleRef swigCPtr;
}
