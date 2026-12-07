using System;
using System.Runtime.InteropServices;

// Token: 0x02000172 RID: 370
public class LoginResponse : MothershipResponse
{
	// Token: 0x0600117B RID: 4475 RVA: 0x000369E8 File Offset: 0x00034BE8
	internal LoginResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.LoginResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600117C RID: 4476 RVA: 0x00036A04 File Offset: 0x00034C04
	internal static HandleRef getCPtr(LoginResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600117D RID: 4477 RVA: 0x00036A1B File Offset: 0x00034C1B
	internal static HandleRef swigRelease(LoginResponse obj)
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

	// Token: 0x0600117E RID: 4478 RVA: 0x00036A54 File Offset: 0x00034C54
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_LoginResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600117F RID: 4479 RVA: 0x00036AD4 File Offset: 0x00034CD4
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.LoginResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000269 RID: 617
	// (get) Token: 0x06001181 RID: 4481 RVA: 0x00036B0A File Offset: 0x00034D0A
	// (set) Token: 0x06001180 RID: 4480 RVA: 0x00036AEF File Offset: 0x00034CEF
	public string MothershipPlayerId
	{
		get
		{
			string result = MothershipApiPINVOKE.LoginResponse_MothershipPlayerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LoginResponse_MothershipPlayerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x06001183 RID: 4483 RVA: 0x00036B3F File Offset: 0x00034D3F
	// (set) Token: 0x06001182 RID: 4482 RVA: 0x00036B24 File Offset: 0x00034D24
	public string ExternalAccountNickname
	{
		get
		{
			string result = MothershipApiPINVOKE.LoginResponse_ExternalAccountNickname_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LoginResponse_ExternalAccountNickname_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700026B RID: 619
	// (get) Token: 0x06001185 RID: 4485 RVA: 0x00036B74 File Offset: 0x00034D74
	// (set) Token: 0x06001184 RID: 4484 RVA: 0x00036B59 File Offset: 0x00034D59
	public string ExternalAccountId
	{
		get
		{
			string result = MothershipApiPINVOKE.LoginResponse_ExternalAccountId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LoginResponse_ExternalAccountId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700026C RID: 620
	// (get) Token: 0x06001187 RID: 4487 RVA: 0x00036BA9 File Offset: 0x00034DA9
	// (set) Token: 0x06001186 RID: 4486 RVA: 0x00036B8E File Offset: 0x00034D8E
	public long ServerTime
	{
		get
		{
			long result = MothershipApiPINVOKE.LoginResponse_ServerTime_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LoginResponse_ServerTime_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700026D RID: 621
	// (get) Token: 0x06001189 RID: 4489 RVA: 0x00036BDE File Offset: 0x00034DDE
	// (set) Token: 0x06001188 RID: 4488 RVA: 0x00036BC3 File Offset: 0x00034DC3
	public long ExpirationTime
	{
		get
		{
			long result = MothershipApiPINVOKE.LoginResponse_ExpirationTime_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LoginResponse_ExpirationTime_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700026E RID: 622
	// (get) Token: 0x0600118B RID: 4491 RVA: 0x00036C18 File Offset: 0x00034E18
	// (set) Token: 0x0600118A RID: 4490 RVA: 0x00036BF8 File Offset: 0x00034DF8
	public StringVector Tags
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.LoginResponse_Tags_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LoginResponse_Tags_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700026F RID: 623
	// (get) Token: 0x0600118D RID: 4493 RVA: 0x00036C70 File Offset: 0x00034E70
	// (set) Token: 0x0600118C RID: 4492 RVA: 0x00036C55 File Offset: 0x00034E55
	public string Token
	{
		get
		{
			string result = MothershipApiPINVOKE.LoginResponse_Token_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LoginResponse_Token_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600118E RID: 4494 RVA: 0x00036C8C File Offset: 0x00034E8C
	public static LoginResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.LoginResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		LoginResponse result = (intPtr == IntPtr.Zero) ? null : new LoginResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600118F RID: 4495 RVA: 0x00036CC9 File Offset: 0x00034EC9
	public LoginResponse() : this(MothershipApiPINVOKE.new_LoginResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000357 RID: 855
	private HandleRef swigCPtr;
}
