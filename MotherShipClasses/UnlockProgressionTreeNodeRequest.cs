using System;
using System.Runtime.InteropServices;

// Token: 0x02000271 RID: 625
public class UnlockProgressionTreeNodeRequest : MothershipRequestShared
{
	// Token: 0x06003F1E RID: 16158 RVA: 0x0006453C File Offset: 0x0006273C
	internal UnlockProgressionTreeNodeRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UnlockProgressionTreeNodeRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003F1F RID: 16159 RVA: 0x00064558 File Offset: 0x00062758
	internal static HandleRef getCPtr(UnlockProgressionTreeNodeRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003F20 RID: 16160 RVA: 0x0006456F File Offset: 0x0006276F
	internal static HandleRef swigRelease(UnlockProgressionTreeNodeRequest obj)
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

	// Token: 0x06003F21 RID: 16161 RVA: 0x000645A8 File Offset: 0x000627A8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UnlockProgressionTreeNodeRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170005AD RID: 1453
	// (get) Token: 0x06003F23 RID: 16163 RVA: 0x00064643 File Offset: 0x00062843
	// (set) Token: 0x06003F22 RID: 16162 RVA: 0x00064628 File Offset: 0x00062828
	public string player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.UnlockProgressionTreeNodeRequest_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UnlockProgressionTreeNodeRequest_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005AE RID: 1454
	// (get) Token: 0x06003F25 RID: 16165 RVA: 0x00064678 File Offset: 0x00062878
	// (set) Token: 0x06003F24 RID: 16164 RVA: 0x0006465D File Offset: 0x0006285D
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.UnlockProgressionTreeNodeRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UnlockProgressionTreeNodeRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005AF RID: 1455
	// (get) Token: 0x06003F27 RID: 16167 RVA: 0x000646AD File Offset: 0x000628AD
	// (set) Token: 0x06003F26 RID: 16166 RVA: 0x00064692 File Offset: 0x00062892
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.UnlockProgressionTreeNodeRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UnlockProgressionTreeNodeRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005B0 RID: 1456
	// (get) Token: 0x06003F29 RID: 16169 RVA: 0x000646E2 File Offset: 0x000628E2
	// (set) Token: 0x06003F28 RID: 16168 RVA: 0x000646C7 File Offset: 0x000628C7
	public string tree_id
	{
		get
		{
			string result = MothershipApiPINVOKE.UnlockProgressionTreeNodeRequest_tree_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UnlockProgressionTreeNodeRequest_tree_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005B1 RID: 1457
	// (get) Token: 0x06003F2B RID: 16171 RVA: 0x00064717 File Offset: 0x00062917
	// (set) Token: 0x06003F2A RID: 16170 RVA: 0x000646FC File Offset: 0x000628FC
	public string node_id
	{
		get
		{
			string result = MothershipApiPINVOKE.UnlockProgressionTreeNodeRequest_node_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UnlockProgressionTreeNodeRequest_node_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005B2 RID: 1458
	// (get) Token: 0x06003F2D RID: 16173 RVA: 0x0006474C File Offset: 0x0006294C
	// (set) Token: 0x06003F2C RID: 16172 RVA: 0x00064731 File Offset: 0x00062931
	public bool IsServerForce
	{
		get
		{
			bool result = MothershipApiPINVOKE.UnlockProgressionTreeNodeRequest_IsServerForce_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UnlockProgressionTreeNodeRequest_IsServerForce_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003F2E RID: 16174 RVA: 0x00064766 File Offset: 0x00062966
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UnlockProgressionTreeNodeRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003F2F RID: 16175 RVA: 0x00064786 File Offset: 0x00062986
	public UnlockProgressionTreeNodeRequest() : this(MothershipApiPINVOKE.new_UnlockProgressionTreeNodeRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000575 RID: 1397
	private HandleRef swigCPtr;
}
