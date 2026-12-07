using System;
using System.Runtime.InteropServices;

// Token: 0x020001DE RID: 478
public class OfferEntitlementChanges : IDisposable
{
	// Token: 0x060035CC RID: 13772 RVA: 0x0004BEAB File Offset: 0x0004A0AB
	internal OfferEntitlementChanges(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060035CD RID: 13773 RVA: 0x0004BEC7 File Offset: 0x0004A0C7
	internal static HandleRef getCPtr(OfferEntitlementChanges obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060035CE RID: 13774 RVA: 0x0004BEDE File Offset: 0x0004A0DE
	internal static HandleRef swigRelease(OfferEntitlementChanges obj)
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

	// Token: 0x060035CF RID: 13775 RVA: 0x0004BF18 File Offset: 0x0004A118
	~OfferEntitlementChanges()
	{
		this.Dispose(false);
	}

	// Token: 0x060035D0 RID: 13776 RVA: 0x0004BF48 File Offset: 0x0004A148
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060035D1 RID: 13777 RVA: 0x0004BF58 File Offset: 0x0004A158
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_OfferEntitlementChanges(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700043A RID: 1082
	// (get) Token: 0x060035D3 RID: 13779 RVA: 0x0004BFF0 File Offset: 0x0004A1F0
	// (set) Token: 0x060035D2 RID: 13778 RVA: 0x0004BFD0 File Offset: 0x0004A1D0
	public StringIntMap Price
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.OfferEntitlementChanges_Price_get(this.swigCPtr);
			StringIntMap result = (intPtr == IntPtr.Zero) ? null : new StringIntMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferEntitlementChanges_Price_set(this.swigCPtr, StringIntMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700043B RID: 1083
	// (get) Token: 0x060035D5 RID: 13781 RVA: 0x0004C048 File Offset: 0x0004A248
	// (set) Token: 0x060035D4 RID: 13780 RVA: 0x0004C02D File Offset: 0x0004A22D
	public int QuantityChange
	{
		get
		{
			int result = MothershipApiPINVOKE.OfferEntitlementChanges_QuantityChange_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.OfferEntitlementChanges_QuantityChange_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060035D6 RID: 13782 RVA: 0x0004C062 File Offset: 0x0004A262
	public bool ParseFromJson(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t object_)
	{
		bool result = MothershipApiPINVOKE.OfferEntitlementChanges_ParseFromJson(this.swigCPtr, SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t.getCPtr(object_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060035D7 RID: 13783 RVA: 0x0004C082 File Offset: 0x0004A282
	public bool ToJson(SWIGTYPE_p_rapidjson__Value offerEntitlementChangesObject, SWIGTYPE_p_rapidjson__Document body)
	{
		bool result = MothershipApiPINVOKE.OfferEntitlementChanges_ToJson(this.swigCPtr, SWIGTYPE_p_rapidjson__Value.getCPtr(offerEntitlementChangesObject), SWIGTYPE_p_rapidjson__Document.getCPtr(body));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060035D8 RID: 13784 RVA: 0x0004C0A8 File Offset: 0x0004A2A8
	public OfferEntitlementChanges() : this(MothershipApiPINVOKE.new_OfferEntitlementChanges(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400045A RID: 1114
	private HandleRef swigCPtr;

	// Token: 0x0400045B RID: 1115
	protected bool swigCMemOwn;

	// Token: 0x0400045C RID: 1116
	public static readonly string Price_name = MothershipApiPINVOKE.OfferEntitlementChanges_Price_name_get();

	// Token: 0x0400045D RID: 1117
	public static readonly string Quantitychange_name = MothershipApiPINVOKE.OfferEntitlementChanges_Quantitychange_name_get();
}
