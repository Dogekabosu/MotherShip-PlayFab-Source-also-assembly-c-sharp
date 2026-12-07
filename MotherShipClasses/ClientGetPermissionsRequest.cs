using System;
using System.Runtime.InteropServices;

// Token: 0x02000031 RID: 49
public class ClientGetPermissionsRequest : MothershipRequest
{
	// Token: 0x0600029F RID: 671 RVA: 0x00009920 File Offset: 0x00007B20
	internal ClientGetPermissionsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ClientGetPermissionsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x0000993C File Offset: 0x00007B3C
	internal static HandleRef getCPtr(ClientGetPermissionsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x00009953 File Offset: 0x00007B53
	internal static HandleRef swigRelease(ClientGetPermissionsRequest obj)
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

	// Token: 0x060002A2 RID: 674 RVA: 0x0000998C File Offset: 0x00007B8C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ClientGetPermissionsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x00009A0C File Offset: 0x00007C0C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ClientGetPermissionsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x00009A2C File Offset: 0x00007C2C
	public ClientGetPermissionsRequest() : this(MothershipApiPINVOKE.new_ClientGetPermissionsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000076 RID: 118
	private HandleRef swigCPtr;
}
