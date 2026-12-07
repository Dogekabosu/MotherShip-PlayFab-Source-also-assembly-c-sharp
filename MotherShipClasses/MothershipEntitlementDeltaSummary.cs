using System;
using System.Runtime.InteropServices;

// Token: 0x02000193 RID: 403
public class MothershipEntitlementDeltaSummary : IDisposable
{
	// Token: 0x06003011 RID: 12305 RVA: 0x0003E548 File Offset: 0x0003C748
	internal MothershipEntitlementDeltaSummary(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003012 RID: 12306 RVA: 0x0003E564 File Offset: 0x0003C764
	internal static HandleRef getCPtr(MothershipEntitlementDeltaSummary obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003013 RID: 12307 RVA: 0x0003E57B File Offset: 0x0003C77B
	internal static HandleRef swigRelease(MothershipEntitlementDeltaSummary obj)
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

	// Token: 0x06003014 RID: 12308 RVA: 0x0003E5B4 File Offset: 0x0003C7B4
	~MothershipEntitlementDeltaSummary()
	{
		this.Dispose(false);
	}

	// Token: 0x06003015 RID: 12309 RVA: 0x0003E5E4 File Offset: 0x0003C7E4
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003016 RID: 12310 RVA: 0x0003E5F4 File Offset: 0x0003C7F4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipEntitlementDeltaSummary(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170002F9 RID: 761
	// (get) Token: 0x06003018 RID: 12312 RVA: 0x0003E687 File Offset: 0x0003C887
	// (set) Token: 0x06003017 RID: 12311 RVA: 0x0003E66C File Offset: 0x0003C86C
	public string entitlement_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementDeltaSummary_entitlement_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementDeltaSummary_entitlement_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002FA RID: 762
	// (get) Token: 0x0600301A RID: 12314 RVA: 0x0003E6BC File Offset: 0x0003C8BC
	// (set) Token: 0x06003019 RID: 12313 RVA: 0x0003E6A1 File Offset: 0x0003C8A1
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementDeltaSummary_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementDeltaSummary_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002FB RID: 763
	// (get) Token: 0x0600301C RID: 12316 RVA: 0x0003E6F1 File Offset: 0x0003C8F1
	// (set) Token: 0x0600301B RID: 12315 RVA: 0x0003E6D6 File Offset: 0x0003C8D6
	public string in_game_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementDeltaSummary_in_game_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementDeltaSummary_in_game_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002FC RID: 764
	// (get) Token: 0x0600301E RID: 12318 RVA: 0x0003E726 File Offset: 0x0003C926
	// (set) Token: 0x0600301D RID: 12317 RVA: 0x0003E70B File Offset: 0x0003C90B
	public string type
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementDeltaSummary_type_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementDeltaSummary_type_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002FD RID: 765
	// (get) Token: 0x06003020 RID: 12320 RVA: 0x0003E75B File Offset: 0x0003C95B
	// (set) Token: 0x0600301F RID: 12319 RVA: 0x0003E740 File Offset: 0x0003C940
	public string display_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementDeltaSummary_display_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementDeltaSummary_display_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002FE RID: 766
	// (get) Token: 0x06003022 RID: 12322 RVA: 0x0003E790 File Offset: 0x0003C990
	// (set) Token: 0x06003021 RID: 12321 RVA: 0x0003E775 File Offset: 0x0003C975
	public string display_description
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementDeltaSummary_display_description_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementDeltaSummary_display_description_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002FF RID: 767
	// (get) Token: 0x06003024 RID: 12324 RVA: 0x0003E7C5 File Offset: 0x0003C9C5
	// (set) Token: 0x06003023 RID: 12323 RVA: 0x0003E7AA File Offset: 0x0003C9AA
	public int change
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipEntitlementDeltaSummary_change_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementDeltaSummary_change_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003025 RID: 12325 RVA: 0x0003E7DF File Offset: 0x0003C9DF
	public bool ParseFromString(string body)
	{
		bool result = MothershipApiPINVOKE.MothershipEntitlementDeltaSummary_ParseFromString(this.swigCPtr, body);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003026 RID: 12326 RVA: 0x0003E7FA File Offset: 0x0003C9FA
	public MothershipEntitlementDeltaSummary() : this(MothershipApiPINVOKE.new_MothershipEntitlementDeltaSummary(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400039D RID: 925
	private HandleRef swigCPtr;

	// Token: 0x0400039E RID: 926
	protected bool swigCMemOwn;
}
