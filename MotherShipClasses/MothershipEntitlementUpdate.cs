using System;
using System.Runtime.InteropServices;

// Token: 0x02000194 RID: 404
public class MothershipEntitlementUpdate : IDisposable
{
	// Token: 0x06003027 RID: 12327 RVA: 0x0003E815 File Offset: 0x0003CA15
	internal MothershipEntitlementUpdate(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003028 RID: 12328 RVA: 0x0003E831 File Offset: 0x0003CA31
	internal static HandleRef getCPtr(MothershipEntitlementUpdate obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003029 RID: 12329 RVA: 0x0003E848 File Offset: 0x0003CA48
	internal static HandleRef swigRelease(MothershipEntitlementUpdate obj)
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

	// Token: 0x0600302A RID: 12330 RVA: 0x0003E880 File Offset: 0x0003CA80
	~MothershipEntitlementUpdate()
	{
		this.Dispose(false);
	}

	// Token: 0x0600302B RID: 12331 RVA: 0x0003E8B0 File Offset: 0x0003CAB0
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600302C RID: 12332 RVA: 0x0003E8C0 File Offset: 0x0003CAC0
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipEntitlementUpdate(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000300 RID: 768
	// (get) Token: 0x0600302E RID: 12334 RVA: 0x0003E953 File Offset: 0x0003CB53
	// (set) Token: 0x0600302D RID: 12333 RVA: 0x0003E938 File Offset: 0x0003CB38
	public string entitlement_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementUpdate_entitlement_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementUpdate_entitlement_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000301 RID: 769
	// (get) Token: 0x06003030 RID: 12336 RVA: 0x0003E988 File Offset: 0x0003CB88
	// (set) Token: 0x0600302F RID: 12335 RVA: 0x0003E96D File Offset: 0x0003CB6D
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementUpdate_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementUpdate_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000302 RID: 770
	// (get) Token: 0x06003032 RID: 12338 RVA: 0x0003E9BD File Offset: 0x0003CBBD
	// (set) Token: 0x06003031 RID: 12337 RVA: 0x0003E9A2 File Offset: 0x0003CBA2
	public string in_game_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementUpdate_in_game_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementUpdate_in_game_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000303 RID: 771
	// (get) Token: 0x06003034 RID: 12340 RVA: 0x0003E9F2 File Offset: 0x0003CBF2
	// (set) Token: 0x06003033 RID: 12339 RVA: 0x0003E9D7 File Offset: 0x0003CBD7
	public string display_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementUpdate_display_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementUpdate_display_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000304 RID: 772
	// (get) Token: 0x06003036 RID: 12342 RVA: 0x0003EA27 File Offset: 0x0003CC27
	// (set) Token: 0x06003035 RID: 12341 RVA: 0x0003EA0C File Offset: 0x0003CC0C
	public string display_description
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipEntitlementUpdate_display_description_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementUpdate_display_description_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000305 RID: 773
	// (get) Token: 0x06003038 RID: 12344 RVA: 0x0003EA5C File Offset: 0x0003CC5C
	// (set) Token: 0x06003037 RID: 12343 RVA: 0x0003EA41 File Offset: 0x0003CC41
	public int quantity
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipEntitlementUpdate_quantity_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipEntitlementUpdate_quantity_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003039 RID: 12345 RVA: 0x0003EA76 File Offset: 0x0003CC76
	public bool ParseFromString(string body)
	{
		bool result = MothershipApiPINVOKE.MothershipEntitlementUpdate_ParseFromString(this.swigCPtr, body);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600303A RID: 12346 RVA: 0x0003EA91 File Offset: 0x0003CC91
	public MothershipEntitlementUpdate() : this(MothershipApiPINVOKE.new_MothershipEntitlementUpdate(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400039F RID: 927
	private HandleRef swigCPtr;

	// Token: 0x040003A0 RID: 928
	protected bool swigCMemOwn;
}
