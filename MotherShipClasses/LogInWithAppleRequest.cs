using System;
using System.Runtime.InteropServices;

// Token: 0x02000173 RID: 371
public class LogInWithAppleRequest : LoginRequest
{
	// Token: 0x06001190 RID: 4496 RVA: 0x00036CE4 File Offset: 0x00034EE4
	internal LogInWithAppleRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.LogInWithAppleRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001191 RID: 4497 RVA: 0x00036D00 File Offset: 0x00034F00
	internal static HandleRef getCPtr(LogInWithAppleRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001192 RID: 4498 RVA: 0x00036D17 File Offset: 0x00034F17
	internal static HandleRef swigRelease(LogInWithAppleRequest obj)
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

	// Token: 0x06001193 RID: 4499 RVA: 0x00036D50 File Offset: 0x00034F50
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_LogInWithAppleRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000270 RID: 624
	// (get) Token: 0x06001195 RID: 4501 RVA: 0x00036DEB File Offset: 0x00034FEB
	// (set) Token: 0x06001194 RID: 4500 RVA: 0x00036DD0 File Offset: 0x00034FD0
	public string Signature
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithAppleRequest_Signature_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithAppleRequest_Signature_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000271 RID: 625
	// (get) Token: 0x06001197 RID: 4503 RVA: 0x00036E20 File Offset: 0x00035020
	// (set) Token: 0x06001196 RID: 4502 RVA: 0x00036E05 File Offset: 0x00035005
	public string TeamPlayerId
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithAppleRequest_TeamPlayerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithAppleRequest_TeamPlayerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000272 RID: 626
	// (get) Token: 0x06001199 RID: 4505 RVA: 0x00036E55 File Offset: 0x00035055
	// (set) Token: 0x06001198 RID: 4504 RVA: 0x00036E3A File Offset: 0x0003503A
	public string CertUri
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithAppleRequest_CertUri_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithAppleRequest_CertUri_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000273 RID: 627
	// (get) Token: 0x0600119B RID: 4507 RVA: 0x00036E8A File Offset: 0x0003508A
	// (set) Token: 0x0600119A RID: 4506 RVA: 0x00036E6F File Offset: 0x0003506F
	public string Salt
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithAppleRequest_Salt_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithAppleRequest_Salt_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000274 RID: 628
	// (get) Token: 0x0600119D RID: 4509 RVA: 0x00036EBF File Offset: 0x000350BF
	// (set) Token: 0x0600119C RID: 4508 RVA: 0x00036EA4 File Offset: 0x000350A4
	public string Timestamp
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithAppleRequest_Timestamp_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithAppleRequest_Timestamp_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000275 RID: 629
	// (get) Token: 0x0600119F RID: 4511 RVA: 0x00036EF4 File Offset: 0x000350F4
	// (set) Token: 0x0600119E RID: 4510 RVA: 0x00036ED9 File Offset: 0x000350D9
	public string GamePlayerId
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithAppleRequest_GamePlayerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithAppleRequest_GamePlayerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060011A0 RID: 4512 RVA: 0x00036F0E File Offset: 0x0003510E
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.LogInWithAppleRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060011A1 RID: 4513 RVA: 0x00036F2E File Offset: 0x0003512E
	public LogInWithAppleRequest() : this(MothershipApiPINVOKE.new_LogInWithAppleRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000358 RID: 856
	private HandleRef swigCPtr;
}
