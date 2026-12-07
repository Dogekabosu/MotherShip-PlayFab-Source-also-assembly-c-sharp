using System;
using System.Runtime.InteropServices;

// Token: 0x0200000B RID: 11
public class AddPlayerAccountLinkResponse : MothershipResponse
{
	// Token: 0x060000DE RID: 222 RVA: 0x00004155 File Offset: 0x00002355
	internal AddPlayerAccountLinkResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AddPlayerAccountLinkResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00004171 File Offset: 0x00002371
	internal static HandleRef getCPtr(AddPlayerAccountLinkResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00004188 File Offset: 0x00002388
	internal static HandleRef swigRelease(AddPlayerAccountLinkResponse obj)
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

	// Token: 0x060000E1 RID: 225 RVA: 0x000041C0 File Offset: 0x000023C0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AddPlayerAccountLinkResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00004240 File Offset: 0x00002440
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.AddPlayerAccountLinkResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x0000425C File Offset: 0x0000245C
	public static AddPlayerAccountLinkResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.AddPlayerAccountLinkResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		AddPlayerAccountLinkResponse result = (intPtr == IntPtr.Zero) ? null : new AddPlayerAccountLinkResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000028 RID: 40
	// (get) Token: 0x060000E5 RID: 229 RVA: 0x000042BC File Offset: 0x000024BC
	// (set) Token: 0x060000E4 RID: 228 RVA: 0x00004299 File Offset: 0x00002499
	public PlayerIdentityVector Identities
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.AddPlayerAccountLinkResponse_Identities_get(this.swigCPtr);
			PlayerIdentityVector result = (intPtr == IntPtr.Zero) ? null : new PlayerIdentityVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AddPlayerAccountLinkResponse_Identities_set(this.swigCPtr, PlayerIdentityVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x000042F9 File Offset: 0x000024F9
	public AddPlayerAccountLinkResponse() : this(MothershipApiPINVOKE.new_AddPlayerAccountLinkResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400001F RID: 31
	private HandleRef swigCPtr;

	// Token: 0x04000020 RID: 32
	public static readonly string identities_name = MothershipApiPINVOKE.AddPlayerAccountLinkResponse_identities_name_get();
}
