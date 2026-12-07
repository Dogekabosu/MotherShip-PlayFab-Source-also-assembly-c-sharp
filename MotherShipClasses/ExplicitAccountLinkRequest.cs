using System;
using System.Runtime.InteropServices;

// Token: 0x020000A3 RID: 163
public class ExplicitAccountLinkRequest : MothershipRequest
{
	// Token: 0x060007AE RID: 1966 RVA: 0x00018F87 File Offset: 0x00017187
	internal ExplicitAccountLinkRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ExplicitAccountLinkRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060007AF RID: 1967 RVA: 0x00018FA3 File Offset: 0x000171A3
	internal static HandleRef getCPtr(ExplicitAccountLinkRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060007B0 RID: 1968 RVA: 0x00018FBA File Offset: 0x000171BA
	internal static HandleRef swigRelease(ExplicitAccountLinkRequest obj)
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

	// Token: 0x060007B1 RID: 1969 RVA: 0x00018FF4 File Offset: 0x000171F4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ExplicitAccountLinkRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060007B2 RID: 1970 RVA: 0x00019074 File Offset: 0x00017274
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ExplicitAccountLinkRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x060007B4 RID: 1972 RVA: 0x000190AF File Offset: 0x000172AF
	// (set) Token: 0x060007B3 RID: 1971 RVA: 0x00019094 File Offset: 0x00017294
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ExplicitAccountLinkRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ExplicitAccountLinkRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000127 RID: 295
	// (get) Token: 0x060007B6 RID: 1974 RVA: 0x000190E4 File Offset: 0x000172E4
	// (set) Token: 0x060007B5 RID: 1973 RVA: 0x000190C9 File Offset: 0x000172C9
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.ExplicitAccountLinkRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ExplicitAccountLinkRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000128 RID: 296
	// (get) Token: 0x060007B8 RID: 1976 RVA: 0x00019119 File Offset: 0x00017319
	// (set) Token: 0x060007B7 RID: 1975 RVA: 0x000190FE File Offset: 0x000172FE
	public string ExternalServiceName
	{
		get
		{
			string result = MothershipApiPINVOKE.ExplicitAccountLinkRequest_ExternalServiceName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ExplicitAccountLinkRequest_ExternalServiceName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000129 RID: 297
	// (get) Token: 0x060007BA RID: 1978 RVA: 0x0001914E File Offset: 0x0001734E
	// (set) Token: 0x060007B9 RID: 1977 RVA: 0x00019133 File Offset: 0x00017333
	public string AppScopedAccountId
	{
		get
		{
			string result = MothershipApiPINVOKE.ExplicitAccountLinkRequest_AppScopedAccountId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ExplicitAccountLinkRequest_AppScopedAccountId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700012A RID: 298
	// (get) Token: 0x060007BC RID: 1980 RVA: 0x00019183 File Offset: 0x00017383
	// (set) Token: 0x060007BB RID: 1979 RVA: 0x00019168 File Offset: 0x00017368
	public string OrgScopedAccountId
	{
		get
		{
			string result = MothershipApiPINVOKE.ExplicitAccountLinkRequest_OrgScopedAccountId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ExplicitAccountLinkRequest_OrgScopedAccountId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700012B RID: 299
	// (get) Token: 0x060007BE RID: 1982 RVA: 0x000191B8 File Offset: 0x000173B8
	// (set) Token: 0x060007BD RID: 1981 RVA: 0x0001919D File Offset: 0x0001739D
	public string Username
	{
		get
		{
			string result = MothershipApiPINVOKE.ExplicitAccountLinkRequest_Username_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ExplicitAccountLinkRequest_Username_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700012C RID: 300
	// (get) Token: 0x060007C0 RID: 1984 RVA: 0x000191ED File Offset: 0x000173ED
	// (set) Token: 0x060007BF RID: 1983 RVA: 0x000191D2 File Offset: 0x000173D2
	public string TargetPlayerId
	{
		get
		{
			string result = MothershipApiPINVOKE.ExplicitAccountLinkRequest_TargetPlayerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ExplicitAccountLinkRequest_TargetPlayerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x00019207 File Offset: 0x00017407
	public ExplicitAccountLinkRequest() : this(MothershipApiPINVOKE.new_ExplicitAccountLinkRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000188 RID: 392
	private HandleRef swigCPtr;
}
