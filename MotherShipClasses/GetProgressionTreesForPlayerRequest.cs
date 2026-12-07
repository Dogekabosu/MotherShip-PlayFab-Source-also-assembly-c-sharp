using System;
using System.Runtime.InteropServices;

// Token: 0x020000E2 RID: 226
public class GetProgressionTreesForPlayerRequest : MothershipRequestShared
{
	// Token: 0x06000A44 RID: 2628 RVA: 0x000212A0 File Offset: 0x0001F4A0
	internal GetProgressionTreesForPlayerRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetProgressionTreesForPlayerRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000A45 RID: 2629 RVA: 0x000212BC File Offset: 0x0001F4BC
	internal static HandleRef getCPtr(GetProgressionTreesForPlayerRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000A46 RID: 2630 RVA: 0x000212D3 File Offset: 0x0001F4D3
	internal static HandleRef swigRelease(GetProgressionTreesForPlayerRequest obj)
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

	// Token: 0x06000A47 RID: 2631 RVA: 0x0002130C File Offset: 0x0001F50C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetProgressionTreesForPlayerRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000175 RID: 373
	// (get) Token: 0x06000A49 RID: 2633 RVA: 0x000213A7 File Offset: 0x0001F5A7
	// (set) Token: 0x06000A48 RID: 2632 RVA: 0x0002138C File Offset: 0x0001F58C
	public string player_id
	{
		get
		{
			string progressionTreesForPlayerRequest_player_id_get = MothershipApiPINVOKE.GetProgressionTreesForPlayerRequest_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTreesForPlayerRequest_player_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTreesForPlayerRequest_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000176 RID: 374
	// (get) Token: 0x06000A4B RID: 2635 RVA: 0x000213DC File Offset: 0x0001F5DC
	// (set) Token: 0x06000A4A RID: 2634 RVA: 0x000213C1 File Offset: 0x0001F5C1
	public string title_id
	{
		get
		{
			string progressionTreesForPlayerRequest_title_id_get = MothershipApiPINVOKE.GetProgressionTreesForPlayerRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTreesForPlayerRequest_title_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTreesForPlayerRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000177 RID: 375
	// (get) Token: 0x06000A4D RID: 2637 RVA: 0x00021411 File Offset: 0x0001F611
	// (set) Token: 0x06000A4C RID: 2636 RVA: 0x000213F6 File Offset: 0x0001F5F6
	public string env_id
	{
		get
		{
			string progressionTreesForPlayerRequest_env_id_get = MothershipApiPINVOKE.GetProgressionTreesForPlayerRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTreesForPlayerRequest_env_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTreesForPlayerRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000178 RID: 376
	// (get) Token: 0x06000A4F RID: 2639 RVA: 0x00021446 File Offset: 0x0001F646
	// (set) Token: 0x06000A4E RID: 2638 RVA: 0x0002142B File Offset: 0x0001F62B
	public string deployment_id
	{
		get
		{
			string progressionTreesForPlayerRequest_deployment_id_get = MothershipApiPINVOKE.GetProgressionTreesForPlayerRequest_deployment_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTreesForPlayerRequest_deployment_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTreesForPlayerRequest_deployment_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000A50 RID: 2640 RVA: 0x00021460 File Offset: 0x0001F660
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetProgressionTreesForPlayerRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000A51 RID: 2641 RVA: 0x00021480 File Offset: 0x0001F680
	public GetProgressionTreesForPlayerRequest() : this(MothershipApiPINVOKE.new_GetProgressionTreesForPlayerRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400021F RID: 543
	private HandleRef swigCPtr;
}
