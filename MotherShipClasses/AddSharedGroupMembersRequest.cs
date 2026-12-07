using System;
using System.Runtime.InteropServices;

// Token: 0x0200000F RID: 15
public class AddSharedGroupMembersRequest : MothershipRequestShared
{
	// Token: 0x06000101 RID: 257 RVA: 0x0000496F File Offset: 0x00002B6F
	internal AddSharedGroupMembersRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AddSharedGroupMembersRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000102 RID: 258 RVA: 0x0000498B File Offset: 0x00002B8B
	internal static HandleRef getCPtr(AddSharedGroupMembersRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000103 RID: 259 RVA: 0x000049A2 File Offset: 0x00002BA2
	internal static HandleRef swigRelease(AddSharedGroupMembersRequest obj)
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

	// Token: 0x06000104 RID: 260 RVA: 0x000049DC File Offset: 0x00002BDC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AddSharedGroupMembersRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000029 RID: 41
	// (get) Token: 0x06000106 RID: 262 RVA: 0x00004A77 File Offset: 0x00002C77
	// (set) Token: 0x06000105 RID: 261 RVA: 0x00004A5C File Offset: 0x00002C5C
	public string sharedGroupId
	{
		get
		{
			string result = MothershipApiPINVOKE.AddSharedGroupMembersRequest_sharedGroupId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AddSharedGroupMembersRequest_sharedGroupId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700002A RID: 42
	// (get) Token: 0x06000108 RID: 264 RVA: 0x00004AB4 File Offset: 0x00002CB4
	// (set) Token: 0x06000107 RID: 263 RVA: 0x00004A91 File Offset: 0x00002C91
	public StringVector mothershipIds
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.AddSharedGroupMembersRequest_mothershipIds_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AddSharedGroupMembersRequest_mothershipIds_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00004AF1 File Offset: 0x00002CF1
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.AddSharedGroupMembersRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600010A RID: 266 RVA: 0x00004B11 File Offset: 0x00002D11
	public AddSharedGroupMembersRequest() : this(MothershipApiPINVOKE.new_AddSharedGroupMembersRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400002A RID: 42
	private HandleRef swigCPtr;
}
