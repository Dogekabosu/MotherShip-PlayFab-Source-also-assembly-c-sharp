using System;
using System.Runtime.InteropServices;

// Token: 0x02000223 RID: 547
public class ServerGetPermissionsRequest : MothershipRequest
{
	// Token: 0x06003A22 RID: 14882 RVA: 0x00057ACC File Offset: 0x00055CCC
	internal ServerGetPermissionsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerGetPermissionsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A23 RID: 14883 RVA: 0x00057AE8 File Offset: 0x00055CE8
	internal static HandleRef getCPtr(ServerGetPermissionsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A24 RID: 14884 RVA: 0x00057AFF File Offset: 0x00055CFF
	internal static HandleRef swigRelease(ServerGetPermissionsRequest obj)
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

	// Token: 0x06003A25 RID: 14885 RVA: 0x00057B38 File Offset: 0x00055D38
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerGetPermissionsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003A26 RID: 14886 RVA: 0x00057BB8 File Offset: 0x00055DB8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ServerGetPermissionsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170004E6 RID: 1254
	// (get) Token: 0x06003A28 RID: 14888 RVA: 0x00057BF8 File Offset: 0x00055DF8
	// (set) Token: 0x06003A27 RID: 14887 RVA: 0x00057BD8 File Offset: 0x00055DD8
	public StringVector player_ids
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ServerGetPermissionsRequest_player_ids_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerGetPermissionsRequest_player_ids_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003A29 RID: 14889 RVA: 0x00057C35 File Offset: 0x00055E35
	public ServerGetPermissionsRequest() : this(MothershipApiPINVOKE.new_ServerGetPermissionsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004E9 RID: 1257
	private HandleRef swigCPtr;
}
