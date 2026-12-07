using System;
using System.Runtime.InteropServices;

// Token: 0x020001D7 RID: 471
public class OfferBinding : IDisposable
{
	// Token: 0x060034C7 RID: 13511 RVA: 0x00049920 File Offset: 0x00047B20
	internal OfferBinding(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060034C8 RID: 13512 RVA: 0x0004993C File Offset: 0x00047B3C
	internal static HandleRef getCPtr(OfferBinding obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060034C9 RID: 13513 RVA: 0x00049953 File Offset: 0x00047B53
	internal static HandleRef swigRelease(OfferBinding obj)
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

	// Token: 0x060034CA RID: 13514 RVA: 0x0004998C File Offset: 0x00047B8C
	~OfferBinding()
	{
		this.Dispose(false);
	}

	// Token: 0x060034CB RID: 13515 RVA: 0x000499BC File Offset: 0x00047BBC
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060034CC RID: 13516 RVA: 0x000499CC File Offset: 0x00047BCC
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_OfferBinding(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000407 RID: 1031
	// (get) Token: 0x060034CE RID: 13518 RVA: 0x00049A5F File Offset: 0x00047C5F
	// (set) Token: 0x060034CD RID: 13517 RVA: 0x00049A44 File Offset: 0x00047C44
	public string offer_binding_id
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferBinding_offer_binding_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferBinding_offer_binding_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000408 RID: 1032
	// (get) Token: 0x060034D0 RID: 13520 RVA: 0x00049A94 File Offset: 0x00047C94
	// (set) Token: 0x060034CF RID: 13519 RVA: 0x00049A79 File Offset: 0x00047C79
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferBinding_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferBinding_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000409 RID: 1033
	// (get) Token: 0x060034D2 RID: 13522 RVA: 0x00049AC9 File Offset: 0x00047CC9
	// (set) Token: 0x060034D1 RID: 13521 RVA: 0x00049AAE File Offset: 0x00047CAE
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferBinding_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferBinding_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700040A RID: 1034
	// (get) Token: 0x060034D4 RID: 13524 RVA: 0x00049AFE File Offset: 0x00047CFE
	// (set) Token: 0x060034D3 RID: 13523 RVA: 0x00049AE3 File Offset: 0x00047CE3
	public string deployment_id
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferBinding_deployment_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferBinding_deployment_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700040B RID: 1035
	// (get) Token: 0x060034D6 RID: 13526 RVA: 0x00049B33 File Offset: 0x00047D33
	// (set) Token: 0x060034D5 RID: 13525 RVA: 0x00049B18 File Offset: 0x00047D18
	public string offer_display_id
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferBinding_offer_display_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferBinding_offer_display_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700040C RID: 1036
	// (get) Token: 0x060034D8 RID: 13528 RVA: 0x00049B68 File Offset: 0x00047D68
	// (set) Token: 0x060034D7 RID: 13527 RVA: 0x00049B4D File Offset: 0x00047D4D
	public string offer_id
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferBinding_offer_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferBinding_offer_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700040D RID: 1037
	// (get) Token: 0x060034DA RID: 13530 RVA: 0x00049B9D File Offset: 0x00047D9D
	// (set) Token: 0x060034D9 RID: 13529 RVA: 0x00049B82 File Offset: 0x00047D82
	public bool committed
	{
		get
		{
			bool result = MothershipApiPINVOKE.OfferBinding_committed_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferBinding_committed_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700040E RID: 1038
	// (get) Token: 0x060034DC RID: 13532 RVA: 0x00049BD2 File Offset: 0x00047DD2
	// (set) Token: 0x060034DB RID: 13531 RVA: 0x00049BB7 File Offset: 0x00047DB7
	public int display_index
	{
		get
		{
			int result = MothershipApiPINVOKE.OfferBinding_display_index_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferBinding_display_index_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060034DD RID: 13533 RVA: 0x00049BEC File Offset: 0x00047DEC
	public bool ParseFromJson(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t object_)
	{
		bool result = MothershipApiPINVOKE.OfferBinding_ParseFromJson(this.swigCPtr, SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t.getCPtr(object_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060034DE RID: 13534 RVA: 0x00049C0C File Offset: 0x00047E0C
	public OfferBinding() : this(MothershipApiPINVOKE.new_OfferBinding(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000435 RID: 1077
	private HandleRef swigCPtr;

	// Token: 0x04000436 RID: 1078
	protected bool swigCMemOwn;

	// Token: 0x04000437 RID: 1079
	public static readonly string offer_binding_id_name = MothershipApiPINVOKE.OfferBinding_offer_binding_id_name_get();

	// Token: 0x04000438 RID: 1080
	public static readonly string title_id_name = MothershipApiPINVOKE.OfferBinding_title_id_name_get();

	// Token: 0x04000439 RID: 1081
	public static readonly string env_id_name = MothershipApiPINVOKE.OfferBinding_env_id_name_get();

	// Token: 0x0400043A RID: 1082
	public static readonly string deployment_id_name = MothershipApiPINVOKE.OfferBinding_deployment_id_name_get();

	// Token: 0x0400043B RID: 1083
	public static readonly string offer_display_id_name = MothershipApiPINVOKE.OfferBinding_offer_display_id_name_get();

	// Token: 0x0400043C RID: 1084
	public static readonly string offer_id_name = MothershipApiPINVOKE.OfferBinding_offer_id_name_get();

	// Token: 0x0400043D RID: 1085
	public static readonly string committed_name = MothershipApiPINVOKE.OfferBinding_committed_name_get();

	// Token: 0x0400043E RID: 1086
	public static readonly string display_index_name = MothershipApiPINVOKE.OfferBinding_display_index_name_get();
}
