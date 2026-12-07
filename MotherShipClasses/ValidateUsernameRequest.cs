using System;
using System.Runtime.InteropServices;

// Token: 0x020002C9 RID: 713
public class ValidateUsernameRequest : MothershipRequestShared
{
	// Token: 0x060043E7 RID: 17383 RVA: 0x00071FA3 File Offset: 0x000701A3
	internal ValidateUsernameRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ValidateUsernameRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060043E8 RID: 17384 RVA: 0x00071FBF File Offset: 0x000701BF
	internal static HandleRef getCPtr(ValidateUsernameRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060043E9 RID: 17385 RVA: 0x00071FD6 File Offset: 0x000701D6
	internal static HandleRef swigRelease(ValidateUsernameRequest obj)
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

	// Token: 0x060043EA RID: 17386 RVA: 0x00072010 File Offset: 0x00070210
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ValidateUsernameRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060043EB RID: 17387 RVA: 0x00072090 File Offset: 0x00070290
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ValidateUsernameRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000671 RID: 1649
	// (get) Token: 0x060043ED RID: 17389 RVA: 0x000720CB File Offset: 0x000702CB
	// (set) Token: 0x060043EC RID: 17388 RVA: 0x000720B0 File Offset: 0x000702B0
	public string username
	{
		get
		{
			string result = MothershipApiPINVOKE.ValidateUsernameRequest_username_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ValidateUsernameRequest_username_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060043EE RID: 17390 RVA: 0x000720E5 File Offset: 0x000702E5
	public ValidateUsernameRequest() : this(MothershipApiPINVOKE.new_ValidateUsernameRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400061F RID: 1567
	private HandleRef swigCPtr;
}
