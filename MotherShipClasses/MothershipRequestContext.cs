using System;
using System.Runtime.InteropServices;

// Token: 0x020001B7 RID: 439
public class MothershipRequestContext : IDisposable
{
	// Token: 0x06003251 RID: 12881 RVA: 0x00043B61 File Offset: 0x00041D61
	internal MothershipRequestContext(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003252 RID: 12882 RVA: 0x00043B7D File Offset: 0x00041D7D
	internal static HandleRef getCPtr(MothershipRequestContext obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003253 RID: 12883 RVA: 0x00043B94 File Offset: 0x00041D94
	internal static HandleRef swigRelease(MothershipRequestContext obj)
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

	// Token: 0x06003254 RID: 12884 RVA: 0x00043BCC File Offset: 0x00041DCC
	~MothershipRequestContext()
	{
		this.Dispose(false);
	}

	// Token: 0x06003255 RID: 12885 RVA: 0x00043BFC File Offset: 0x00041DFC
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003256 RID: 12886 RVA: 0x00043C0C File Offset: 0x00041E0C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipRequestContext(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700038A RID: 906
	// (get) Token: 0x06003258 RID: 12888 RVA: 0x00043C9F File Offset: 0x00041E9F
	// (set) Token: 0x06003257 RID: 12887 RVA: 0x00043C84 File Offset: 0x00041E84
	public string OrgId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipRequestContext_OrgId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRequestContext_OrgId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700038B RID: 907
	// (get) Token: 0x0600325A RID: 12890 RVA: 0x00043CD4 File Offset: 0x00041ED4
	// (set) Token: 0x06003259 RID: 12889 RVA: 0x00043CB9 File Offset: 0x00041EB9
	public bool OrgIdIsSet
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipRequestContext_OrgIdIsSet_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRequestContext_OrgIdIsSet_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700038C RID: 908
	// (get) Token: 0x0600325C RID: 12892 RVA: 0x00043D09 File Offset: 0x00041F09
	// (set) Token: 0x0600325B RID: 12891 RVA: 0x00043CEE File Offset: 0x00041EEE
	public string TitleId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipRequestContext_TitleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRequestContext_TitleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700038D RID: 909
	// (get) Token: 0x0600325E RID: 12894 RVA: 0x00043D3E File Offset: 0x00041F3E
	// (set) Token: 0x0600325D RID: 12893 RVA: 0x00043D23 File Offset: 0x00041F23
	public bool TitleIdIsSet
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipRequestContext_TitleIdIsSet_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRequestContext_TitleIdIsSet_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700038E RID: 910
	// (get) Token: 0x06003260 RID: 12896 RVA: 0x00043D73 File Offset: 0x00041F73
	// (set) Token: 0x0600325F RID: 12895 RVA: 0x00043D58 File Offset: 0x00041F58
	public string EnvironmentId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipRequestContext_EnvironmentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRequestContext_EnvironmentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700038F RID: 911
	// (get) Token: 0x06003262 RID: 12898 RVA: 0x00043DA8 File Offset: 0x00041FA8
	// (set) Token: 0x06003261 RID: 12897 RVA: 0x00043D8D File Offset: 0x00041F8D
	public bool EnvironmentIdIsSet
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipRequestContext_EnvironmentIdIsSet_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRequestContext_EnvironmentIdIsSet_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000390 RID: 912
	// (get) Token: 0x06003264 RID: 12900 RVA: 0x00043DDD File Offset: 0x00041FDD
	// (set) Token: 0x06003263 RID: 12899 RVA: 0x00043DC2 File Offset: 0x00041FC2
	public string DeploymentId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipRequestContext_DeploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRequestContext_DeploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000391 RID: 913
	// (get) Token: 0x06003266 RID: 12902 RVA: 0x00043E12 File Offset: 0x00042012
	// (set) Token: 0x06003265 RID: 12901 RVA: 0x00043DF7 File Offset: 0x00041FF7
	public bool DeploymentIdIsSet
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipRequestContext_DeploymentIdIsSet_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRequestContext_DeploymentIdIsSet_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000392 RID: 914
	// (get) Token: 0x06003268 RID: 12904 RVA: 0x00043E47 File Offset: 0x00042047
	// (set) Token: 0x06003267 RID: 12903 RVA: 0x00043E2C File Offset: 0x0004202C
	public string SessionId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipRequestContext_SessionId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRequestContext_SessionId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000393 RID: 915
	// (get) Token: 0x0600326A RID: 12906 RVA: 0x00043E7C File Offset: 0x0004207C
	// (set) Token: 0x06003269 RID: 12905 RVA: 0x00043E61 File Offset: 0x00042061
	public bool SessionIdIsSet
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipRequestContext_SessionIdIsSet_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRequestContext_SessionIdIsSet_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000394 RID: 916
	// (get) Token: 0x0600326C RID: 12908 RVA: 0x00043EB1 File Offset: 0x000420B1
	// (set) Token: 0x0600326B RID: 12907 RVA: 0x00043E96 File Offset: 0x00042096
	public string Language
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipRequestContext_Language_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRequestContext_Language_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000395 RID: 917
	// (get) Token: 0x0600326E RID: 12910 RVA: 0x00043EE6 File Offset: 0x000420E6
	// (set) Token: 0x0600326D RID: 12909 RVA: 0x00043ECB File Offset: 0x000420CB
	public bool LanguageIsSet
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipRequestContext_LanguageIsSet_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipRequestContext_LanguageIsSet_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600326F RID: 12911 RVA: 0x00043F00 File Offset: 0x00042100
	public MothershipRequestContext() : this(MothershipApiPINVOKE.new_MothershipRequestContext(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003F0 RID: 1008
	private HandleRef swigCPtr;

	// Token: 0x040003F1 RID: 1009
	protected bool swigCMemOwn;
}
