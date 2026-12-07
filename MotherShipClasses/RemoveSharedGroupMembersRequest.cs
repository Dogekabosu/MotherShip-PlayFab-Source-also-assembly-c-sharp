using System;
using System.Runtime.InteropServices;

// Token: 0x02000205 RID: 517
public class RemoveSharedGroupMembersRequest : MothershipRequestShared
{
	// Token: 0x060038F4 RID: 14580 RVA: 0x00053E6F File Offset: 0x0005206F
	internal RemoveSharedGroupMembersRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RemoveSharedGroupMembersRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060038F5 RID: 14581 RVA: 0x00053E8B File Offset: 0x0005208B
	internal static HandleRef getCPtr(RemoveSharedGroupMembersRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060038F6 RID: 14582 RVA: 0x00053EA2 File Offset: 0x000520A2
	internal static HandleRef swigRelease(RemoveSharedGroupMembersRequest obj)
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

	// Token: 0x060038F7 RID: 14583 RVA: 0x00053EDC File Offset: 0x000520DC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RemoveSharedGroupMembersRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170004BF RID: 1215
	// (get) Token: 0x060038F9 RID: 14585 RVA: 0x00053F77 File Offset: 0x00052177
	// (set) Token: 0x060038F8 RID: 14584 RVA: 0x00053F5C File Offset: 0x0005215C
	public string sharedGroupId
	{
		get
		{
			string result = MothershipApiPINVOKE.RemoveSharedGroupMembersRequest_sharedGroupId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RemoveSharedGroupMembersRequest_sharedGroupId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004C0 RID: 1216
	// (get) Token: 0x060038FB RID: 14587 RVA: 0x00053FB4 File Offset: 0x000521B4
	// (set) Token: 0x060038FA RID: 14586 RVA: 0x00053F91 File Offset: 0x00052191
	public StringVector mothershipIds
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.RemoveSharedGroupMembersRequest_mothershipIds_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RemoveSharedGroupMembersRequest_mothershipIds_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060038FC RID: 14588 RVA: 0x00053FF1 File Offset: 0x000521F1
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.RemoveSharedGroupMembersRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060038FD RID: 14589 RVA: 0x00054011 File Offset: 0x00052211
	public RemoveSharedGroupMembersRequest() : this(MothershipApiPINVOKE.new_RemoveSharedGroupMembersRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004A9 RID: 1193
	private HandleRef swigCPtr;
}
