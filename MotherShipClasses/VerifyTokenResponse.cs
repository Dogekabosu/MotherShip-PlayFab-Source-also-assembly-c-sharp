using System;
using System.Runtime.InteropServices;

// Token: 0x020002CE RID: 718
public class VerifyTokenResponse : MothershipResponse
{
	// Token: 0x06004416 RID: 17430 RVA: 0x00072885 File Offset: 0x00070A85
	internal VerifyTokenResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.VerifyTokenResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004417 RID: 17431 RVA: 0x000728A1 File Offset: 0x00070AA1
	internal static HandleRef getCPtr(VerifyTokenResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004418 RID: 17432 RVA: 0x000728B8 File Offset: 0x00070AB8
	internal static HandleRef swigRelease(VerifyTokenResponse obj)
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

	// Token: 0x06004419 RID: 17433 RVA: 0x000728F0 File Offset: 0x00070AF0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_VerifyTokenResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600441A RID: 17434 RVA: 0x00072970 File Offset: 0x00070B70
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.VerifyTokenResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600441B RID: 17435 RVA: 0x0007298C File Offset: 0x00070B8C
	public static VerifyTokenResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.VerifyTokenResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		VerifyTokenResponse result = (intPtr == IntPtr.Zero) ? null : new VerifyTokenResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000677 RID: 1655
	// (get) Token: 0x0600441D RID: 17437 RVA: 0x000729E4 File Offset: 0x00070BE4
	// (set) Token: 0x0600441C RID: 17436 RVA: 0x000729C9 File Offset: 0x00070BC9
	public string MothershipPlayerId
	{
		get
		{
			string result = MothershipApiPINVOKE.VerifyTokenResponse_MothershipPlayerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.VerifyTokenResponse_MothershipPlayerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000678 RID: 1656
	// (get) Token: 0x0600441F RID: 17439 RVA: 0x00072A19 File Offset: 0x00070C19
	// (set) Token: 0x0600441E RID: 17438 RVA: 0x000729FE File Offset: 0x00070BFE
	public string ExternalAccountNickname
	{
		get
		{
			string result = MothershipApiPINVOKE.VerifyTokenResponse_ExternalAccountNickname_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.VerifyTokenResponse_ExternalAccountNickname_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000679 RID: 1657
	// (get) Token: 0x06004421 RID: 17441 RVA: 0x00072A4E File Offset: 0x00070C4E
	// (set) Token: 0x06004420 RID: 17440 RVA: 0x00072A33 File Offset: 0x00070C33
	public string ExternalAccountId
	{
		get
		{
			string result = MothershipApiPINVOKE.VerifyTokenResponse_ExternalAccountId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.VerifyTokenResponse_ExternalAccountId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700067A RID: 1658
	// (get) Token: 0x06004423 RID: 17443 RVA: 0x00072A83 File Offset: 0x00070C83
	// (set) Token: 0x06004422 RID: 17442 RVA: 0x00072A68 File Offset: 0x00070C68
	public string ExternalAccountOrgScopedId
	{
		get
		{
			string result = MothershipApiPINVOKE.VerifyTokenResponse_ExternalAccountOrgScopedId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.VerifyTokenResponse_ExternalAccountOrgScopedId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700067B RID: 1659
	// (get) Token: 0x06004425 RID: 17445 RVA: 0x00072AB8 File Offset: 0x00070CB8
	// (set) Token: 0x06004424 RID: 17444 RVA: 0x00072A9D File Offset: 0x00070C9D
	public string ExternalAccountType
	{
		get
		{
			string result = MothershipApiPINVOKE.VerifyTokenResponse_ExternalAccountType_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.VerifyTokenResponse_ExternalAccountType_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700067C RID: 1660
	// (get) Token: 0x06004427 RID: 17447 RVA: 0x00072AF4 File Offset: 0x00070CF4
	// (set) Token: 0x06004426 RID: 17446 RVA: 0x00072AD2 File Offset: 0x00070CD2
	public StringVector Tags
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.VerifyTokenResponse_Tags_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.VerifyTokenResponse_Tags_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06004428 RID: 17448 RVA: 0x00072B31 File Offset: 0x00070D31
	public VerifyTokenResponse() : this(MothershipApiPINVOKE.new_VerifyTokenResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000627 RID: 1575
	private HandleRef swigCPtr;
}
