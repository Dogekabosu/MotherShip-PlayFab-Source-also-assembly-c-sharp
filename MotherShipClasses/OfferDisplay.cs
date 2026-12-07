using System;
using System.Runtime.InteropServices;

// Token: 0x020001DC RID: 476
public class OfferDisplay : IDisposable
{
	// Token: 0x06003589 RID: 13705 RVA: 0x0004B4E7 File Offset: 0x000496E7
	internal OfferDisplay(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600358A RID: 13706 RVA: 0x0004B503 File Offset: 0x00049703
	internal static HandleRef getCPtr(OfferDisplay obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600358B RID: 13707 RVA: 0x0004B51A File Offset: 0x0004971A
	internal static HandleRef swigRelease(OfferDisplay obj)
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

	// Token: 0x0600358C RID: 13708 RVA: 0x0004B554 File Offset: 0x00049754
	~OfferDisplay()
	{
		this.Dispose(false);
	}

	// Token: 0x0600358D RID: 13709 RVA: 0x0004B584 File Offset: 0x00049784
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600358E RID: 13710 RVA: 0x0004B594 File Offset: 0x00049794
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_OfferDisplay(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700042F RID: 1071
	// (get) Token: 0x06003590 RID: 13712 RVA: 0x0004B627 File Offset: 0x00049827
	// (set) Token: 0x0600358F RID: 13711 RVA: 0x0004B60C File Offset: 0x0004980C
	public string offer_display_id
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferDisplay_offer_display_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferDisplay_offer_display_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000430 RID: 1072
	// (get) Token: 0x06003592 RID: 13714 RVA: 0x0004B65C File Offset: 0x0004985C
	// (set) Token: 0x06003591 RID: 13713 RVA: 0x0004B641 File Offset: 0x00049841
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferDisplay_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferDisplay_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000431 RID: 1073
	// (get) Token: 0x06003594 RID: 13716 RVA: 0x0004B691 File Offset: 0x00049891
	// (set) Token: 0x06003593 RID: 13715 RVA: 0x0004B676 File Offset: 0x00049876
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferDisplay_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferDisplay_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000432 RID: 1074
	// (get) Token: 0x06003596 RID: 13718 RVA: 0x0004B6C6 File Offset: 0x000498C6
	// (set) Token: 0x06003595 RID: 13717 RVA: 0x0004B6AB File Offset: 0x000498AB
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.OfferDisplay_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferDisplay_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003597 RID: 13719 RVA: 0x0004B6E0 File Offset: 0x000498E0
	public bool ParseFromJson(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t object_)
	{
		bool result = MothershipApiPINVOKE.OfferDisplay_ParseFromJson(this.swigCPtr, SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t.getCPtr(object_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003598 RID: 13720 RVA: 0x0004B700 File Offset: 0x00049900
	public OfferDisplay() : this(MothershipApiPINVOKE.new_OfferDisplay(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000452 RID: 1106
	private HandleRef swigCPtr;

	// Token: 0x04000453 RID: 1107
	protected bool swigCMemOwn;

	// Token: 0x04000454 RID: 1108
	public static readonly string offer_display_id_name = MothershipApiPINVOKE.OfferDisplay_offer_display_id_name_get();

	// Token: 0x04000455 RID: 1109
	public static readonly string title_id_name = MothershipApiPINVOKE.OfferDisplay_title_id_name_get();

	// Token: 0x04000456 RID: 1110
	public static readonly string env_id_name = MothershipApiPINVOKE.OfferDisplay_env_id_name_get();

	// Token: 0x04000457 RID: 1111
	public static readonly string name_name = MothershipApiPINVOKE.OfferDisplay_name_name_get();
}
