using System;
using System.Runtime.InteropServices;

// Token: 0x0200016E RID: 366
public class LockProgressionTreeNodeRequest : MothershipRequest
{
	// Token: 0x0600114F RID: 4431 RVA: 0x00036110 File Offset: 0x00034310
	internal LockProgressionTreeNodeRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.LockProgressionTreeNodeRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x0003612C File Offset: 0x0003432C
	internal static HandleRef getCPtr(LockProgressionTreeNodeRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x00036143 File Offset: 0x00034343
	internal static HandleRef swigRelease(LockProgressionTreeNodeRequest obj)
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

	// Token: 0x06001152 RID: 4434 RVA: 0x0003617C File Offset: 0x0003437C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_LockProgressionTreeNodeRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06001153 RID: 4435 RVA: 0x000361FC File Offset: 0x000343FC
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.LockProgressionTreeNodeRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000262 RID: 610
	// (get) Token: 0x06001155 RID: 4437 RVA: 0x00036237 File Offset: 0x00034437
	// (set) Token: 0x06001154 RID: 4436 RVA: 0x0003621C File Offset: 0x0003441C
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.LockProgressionTreeNodeRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LockProgressionTreeNodeRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000263 RID: 611
	// (get) Token: 0x06001157 RID: 4439 RVA: 0x0003626C File Offset: 0x0003446C
	// (set) Token: 0x06001156 RID: 4438 RVA: 0x00036251 File Offset: 0x00034451
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.LockProgressionTreeNodeRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LockProgressionTreeNodeRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000264 RID: 612
	// (get) Token: 0x06001159 RID: 4441 RVA: 0x000362A1 File Offset: 0x000344A1
	// (set) Token: 0x06001158 RID: 4440 RVA: 0x00036286 File Offset: 0x00034486
	public string treeId
	{
		get
		{
			string result = MothershipApiPINVOKE.LockProgressionTreeNodeRequest_treeId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LockProgressionTreeNodeRequest_treeId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000265 RID: 613
	// (get) Token: 0x0600115B RID: 4443 RVA: 0x000362D6 File Offset: 0x000344D6
	// (set) Token: 0x0600115A RID: 4442 RVA: 0x000362BB File Offset: 0x000344BB
	public string node_id
	{
		get
		{
			string result = MothershipApiPINVOKE.LockProgressionTreeNodeRequest_node_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LockProgressionTreeNodeRequest_node_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000266 RID: 614
	// (get) Token: 0x0600115D RID: 4445 RVA: 0x0003630B File Offset: 0x0003450B
	// (set) Token: 0x0600115C RID: 4444 RVA: 0x000362F0 File Offset: 0x000344F0
	public string mothership_player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.LockProgressionTreeNodeRequest_mothership_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LockProgressionTreeNodeRequest_mothership_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000267 RID: 615
	// (get) Token: 0x0600115F RID: 4447 RVA: 0x00036340 File Offset: 0x00034540
	// (set) Token: 0x0600115E RID: 4446 RVA: 0x00036325 File Offset: 0x00034525
	public bool refund_costs
	{
		get
		{
			bool result = MothershipApiPINVOKE.LockProgressionTreeNodeRequest_refund_costs_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LockProgressionTreeNodeRequest_refund_costs_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000268 RID: 616
	// (get) Token: 0x06001161 RID: 4449 RVA: 0x00036375 File Offset: 0x00034575
	// (set) Token: 0x06001160 RID: 4448 RVA: 0x0003635A File Offset: 0x0003455A
	public bool rewind_rewards
	{
		get
		{
			bool result = MothershipApiPINVOKE.LockProgressionTreeNodeRequest_rewind_rewards_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LockProgressionTreeNodeRequest_rewind_rewards_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x0003638F File Offset: 0x0003458F
	public LockProgressionTreeNodeRequest() : this(MothershipApiPINVOKE.new_LockProgressionTreeNodeRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400034D RID: 845
	private HandleRef swigCPtr;
}
