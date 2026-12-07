using System;
using System.Runtime.InteropServices;

// Token: 0x02000042 RID: 66
public class CreateEntitlementCatalogItemRequest : MothershipRequest
{
	// Token: 0x06000378 RID: 888 RVA: 0x0000C0BB File Offset: 0x0000A2BB
	internal CreateEntitlementCatalogItemRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateEntitlementCatalogItemRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000379 RID: 889 RVA: 0x0000C0D7 File Offset: 0x0000A2D7
	internal static HandleRef getCPtr(CreateEntitlementCatalogItemRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600037A RID: 890 RVA: 0x0000C0EE File Offset: 0x0000A2EE
	internal static HandleRef swigRelease(CreateEntitlementCatalogItemRequest obj)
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

	// Token: 0x0600037B RID: 891 RVA: 0x0000C128 File Offset: 0x0000A328
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateEntitlementCatalogItemRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600037C RID: 892 RVA: 0x0000C1A8 File Offset: 0x0000A3A8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateEntitlementCatalogItemRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000076 RID: 118
	// (get) Token: 0x0600037E RID: 894 RVA: 0x0000C1E3 File Offset: 0x0000A3E3
	// (set) Token: 0x0600037D RID: 893 RVA: 0x0000C1C8 File Offset: 0x0000A3C8
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateEntitlementCatalogItemRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateEntitlementCatalogItemRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000077 RID: 119
	// (get) Token: 0x06000380 RID: 896 RVA: 0x0000C218 File Offset: 0x0000A418
	// (set) Token: 0x0600037F RID: 895 RVA: 0x0000C1FD File Offset: 0x0000A3FD
	public string inGameId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateEntitlementCatalogItemRequest_inGameId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateEntitlementCatalogItemRequest_inGameId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000078 RID: 120
	// (get) Token: 0x06000382 RID: 898 RVA: 0x0000C24D File Offset: 0x0000A44D
	// (set) Token: 0x06000381 RID: 897 RVA: 0x0000C232 File Offset: 0x0000A432
	public string type
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateEntitlementCatalogItemRequest_type_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateEntitlementCatalogItemRequest_type_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000079 RID: 121
	// (get) Token: 0x06000384 RID: 900 RVA: 0x0000C282 File Offset: 0x0000A482
	// (set) Token: 0x06000383 RID: 899 RVA: 0x0000C267 File Offset: 0x0000A467
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateEntitlementCatalogItemRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateEntitlementCatalogItemRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700007A RID: 122
	// (get) Token: 0x06000386 RID: 902 RVA: 0x0000C2B7 File Offset: 0x0000A4B7
	// (set) Token: 0x06000385 RID: 901 RVA: 0x0000C29C File Offset: 0x0000A49C
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateEntitlementCatalogItemRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateEntitlementCatalogItemRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000387 RID: 903 RVA: 0x0000C2D1 File Offset: 0x0000A4D1
	public CreateEntitlementCatalogItemRequest() : this(MothershipApiPINVOKE.new_CreateEntitlementCatalogItemRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000098 RID: 152
	private HandleRef swigCPtr;
}
