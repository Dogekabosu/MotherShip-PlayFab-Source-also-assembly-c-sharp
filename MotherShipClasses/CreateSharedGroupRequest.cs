using System;
using System.Runtime.InteropServices;

// Token: 0x02000069 RID: 105
public class CreateSharedGroupRequest : MothershipRequestShared
{
	// Token: 0x0600054F RID: 1359 RVA: 0x0001188F File Offset: 0x0000FA8F
	internal CreateSharedGroupRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateSharedGroupRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000550 RID: 1360 RVA: 0x000118AB File Offset: 0x0000FAAB
	internal static HandleRef getCPtr(CreateSharedGroupRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000551 RID: 1361 RVA: 0x000118C2 File Offset: 0x0000FAC2
	internal static HandleRef swigRelease(CreateSharedGroupRequest obj)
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

	// Token: 0x06000552 RID: 1362 RVA: 0x000118FC File Offset: 0x0000FAFC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateSharedGroupRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000553 RID: 1363 RVA: 0x0001197C File Offset: 0x0000FB7C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateSharedGroupRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000CE RID: 206
	// (get) Token: 0x06000555 RID: 1365 RVA: 0x000119B7 File Offset: 0x0000FBB7
	// (set) Token: 0x06000554 RID: 1364 RVA: 0x0001199C File Offset: 0x0000FB9C
	public string sharedGroupId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateSharedGroupRequest_sharedGroupId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateSharedGroupRequest_sharedGroupId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000556 RID: 1366 RVA: 0x000119D1 File Offset: 0x0000FBD1
	public CreateSharedGroupRequest() : this(MothershipApiPINVOKE.new_CreateSharedGroupRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400010B RID: 267
	private HandleRef swigCPtr;
}
