using System;
using System.Runtime.InteropServices;

// Token: 0x02000254 RID: 596
public class SubscriptionPricingAndTerms : IDisposable
{
	// Token: 0x06003D07 RID: 15623 RVA: 0x0005F777 File Offset: 0x0005D977
	internal SubscriptionPricingAndTerms(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003D08 RID: 15624 RVA: 0x0005F793 File Offset: 0x0005D993
	internal static HandleRef getCPtr(SubscriptionPricingAndTerms obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003D09 RID: 15625 RVA: 0x0005F7AA File Offset: 0x0005D9AA
	internal static HandleRef swigRelease(SubscriptionPricingAndTerms obj)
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

	// Token: 0x06003D0A RID: 15626 RVA: 0x0005F7E4 File Offset: 0x0005D9E4
	~SubscriptionPricingAndTerms()
	{
		this.Dispose(false);
	}

	// Token: 0x06003D0B RID: 15627 RVA: 0x0005F814 File Offset: 0x0005DA14
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003D0C RID: 15628 RVA: 0x0005F824 File Offset: 0x0005DA24
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SubscriptionPricingAndTerms(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000562 RID: 1378
	// (get) Token: 0x06003D0E RID: 15630 RVA: 0x0005F8B7 File Offset: 0x0005DAB7
	// (set) Token: 0x06003D0D RID: 15629 RVA: 0x0005F89C File Offset: 0x0005DA9C
	public int PriceInUSDCents
	{
		get
		{
			int result = MothershipApiPINVOKE.SubscriptionPricingAndTerms_PriceInUSDCents_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SubscriptionPricingAndTerms_PriceInUSDCents_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000563 RID: 1379
	// (get) Token: 0x06003D10 RID: 15632 RVA: 0x0005F8EC File Offset: 0x0005DAEC
	// (set) Token: 0x06003D0F RID: 15631 RVA: 0x0005F8D1 File Offset: 0x0005DAD1
	public int SubscriptionBillingFrequency
	{
		get
		{
			int result = MothershipApiPINVOKE.SubscriptionPricingAndTerms_SubscriptionBillingFrequency_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SubscriptionPricingAndTerms_SubscriptionBillingFrequency_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000564 RID: 1380
	// (get) Token: 0x06003D12 RID: 15634 RVA: 0x0005F921 File Offset: 0x0005DB21
	// (set) Token: 0x06003D11 RID: 15633 RVA: 0x0005F906 File Offset: 0x0005DB06
	public string SubscriptionBillingFrequencyUnit
	{
		get
		{
			string result = MothershipApiPINVOKE.SubscriptionPricingAndTerms_SubscriptionBillingFrequencyUnit_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SubscriptionPricingAndTerms_SubscriptionBillingFrequencyUnit_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003D13 RID: 15635 RVA: 0x0005F93B File Offset: 0x0005DB3B
	public bool ParseFromString(string string_)
	{
		bool result = MothershipApiPINVOKE.SubscriptionPricingAndTerms_ParseFromString(this.swigCPtr, string_);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D14 RID: 15636 RVA: 0x0005F956 File Offset: 0x0005DB56
	public bool ParseFromJson(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t object_)
	{
		bool result = MothershipApiPINVOKE.SubscriptionPricingAndTerms_ParseFromJson(this.swigCPtr, SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t.getCPtr(object_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D15 RID: 15637 RVA: 0x0005F976 File Offset: 0x0005DB76
	public SubscriptionPricingAndTerms() : this(MothershipApiPINVOKE.new_SubscriptionPricingAndTerms(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000548 RID: 1352
	private HandleRef swigCPtr;

	// Token: 0x04000549 RID: 1353
	protected bool swigCMemOwn;
}
