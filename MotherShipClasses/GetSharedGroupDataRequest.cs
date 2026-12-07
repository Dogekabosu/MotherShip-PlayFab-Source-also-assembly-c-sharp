using System;
using System.Runtime.InteropServices;

// Token: 0x020000EA RID: 234
public class GetSharedGroupDataRequest : MothershipRequestShared
{
	// Token: 0x06000A93 RID: 2707 RVA: 0x000222BB File Offset: 0x000204BB
	internal GetSharedGroupDataRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetSharedGroupDataRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000A94 RID: 2708 RVA: 0x000222D7 File Offset: 0x000204D7
	internal static HandleRef getCPtr(GetSharedGroupDataRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000A95 RID: 2709 RVA: 0x000222EE File Offset: 0x000204EE
	internal static HandleRef swigRelease(GetSharedGroupDataRequest obj)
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

	// Token: 0x06000A96 RID: 2710 RVA: 0x00022328 File Offset: 0x00020528
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetSharedGroupDataRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700017E RID: 382
	// (get) Token: 0x06000A98 RID: 2712 RVA: 0x000223C3 File Offset: 0x000205C3
	// (set) Token: 0x06000A97 RID: 2711 RVA: 0x000223A8 File Offset: 0x000205A8
	public string sharedGroupId
	{
		get
		{
			string sharedGroupDataRequest_sharedGroupId_get = MothershipApiPINVOKE.GetSharedGroupDataRequest_sharedGroupId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return sharedGroupDataRequest_sharedGroupId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetSharedGroupDataRequest_sharedGroupId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700017F RID: 383
	// (get) Token: 0x06000A9A RID: 2714 RVA: 0x000223F8 File Offset: 0x000205F8
	// (set) Token: 0x06000A99 RID: 2713 RVA: 0x000223DD File Offset: 0x000205DD
	public bool getMembers
	{
		get
		{
			bool sharedGroupDataRequest_getMembers_get = MothershipApiPINVOKE.GetSharedGroupDataRequest_getMembers_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return sharedGroupDataRequest_getMembers_get;
		}
		set
		{
			MothershipApiPINVOKE.GetSharedGroupDataRequest_getMembers_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000180 RID: 384
	// (get) Token: 0x06000A9C RID: 2716 RVA: 0x00022434 File Offset: 0x00020634
	// (set) Token: 0x06000A9B RID: 2715 RVA: 0x00022412 File Offset: 0x00020612
	public StringVector keys
	{
		get
		{
			IntPtr sharedGroupDataRequest_keys_get = MothershipApiPINVOKE.GetSharedGroupDataRequest_keys_get(this.swigCPtr);
			StringVector result = (sharedGroupDataRequest_keys_get == IntPtr.Zero) ? null : new StringVector(sharedGroupDataRequest_keys_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetSharedGroupDataRequest_keys_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000A9D RID: 2717 RVA: 0x00022471 File Offset: 0x00020671
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetSharedGroupDataRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000A9E RID: 2718 RVA: 0x00022491 File Offset: 0x00020691
	public GetSharedGroupDataRequest() : this(MothershipApiPINVOKE.new_GetSharedGroupDataRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000231 RID: 561
	private HandleRef swigCPtr;
}
