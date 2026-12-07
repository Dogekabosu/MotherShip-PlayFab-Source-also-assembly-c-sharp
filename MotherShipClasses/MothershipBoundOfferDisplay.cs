using System;
using System.Runtime.InteropServices;

// Token: 0x0200018D RID: 397
public class MothershipBoundOfferDisplay : IDisposable
{
	// Token: 0x06002F61 RID: 12129 RVA: 0x0003CD23 File Offset: 0x0003AF23
	internal MothershipBoundOfferDisplay(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06002F62 RID: 12130 RVA: 0x0003CD3F File Offset: 0x0003AF3F
	internal static HandleRef getCPtr(MothershipBoundOfferDisplay obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06002F63 RID: 12131 RVA: 0x0003CD56 File Offset: 0x0003AF56
	internal static HandleRef swigRelease(MothershipBoundOfferDisplay obj)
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

	// Token: 0x06002F64 RID: 12132 RVA: 0x0003CD90 File Offset: 0x0003AF90
	~MothershipBoundOfferDisplay()
	{
		this.Dispose(false);
	}

	// Token: 0x06002F65 RID: 12133 RVA: 0x0003CDC0 File Offset: 0x0003AFC0
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06002F66 RID: 12134 RVA: 0x0003CDD0 File Offset: 0x0003AFD0
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipBoundOfferDisplay(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170002E5 RID: 741
	// (get) Token: 0x06002F68 RID: 12136 RVA: 0x0003CE63 File Offset: 0x0003B063
	// (set) Token: 0x06002F67 RID: 12135 RVA: 0x0003CE48 File Offset: 0x0003B048
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipBoundOfferDisplay_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBoundOfferDisplay_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002E6 RID: 742
	// (get) Token: 0x06002F6A RID: 12138 RVA: 0x0003CE98 File Offset: 0x0003B098
	// (set) Token: 0x06002F69 RID: 12137 RVA: 0x0003CE7D File Offset: 0x0003B07D
	public string offer_display_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipBoundOfferDisplay_offer_display_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBoundOfferDisplay_offer_display_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002E7 RID: 743
	// (get) Token: 0x06002F6C RID: 12140 RVA: 0x0003CED4 File Offset: 0x0003B0D4
	// (set) Token: 0x06002F6B RID: 12139 RVA: 0x0003CEB2 File Offset: 0x0003B0B2
	public NormalizedOffersVector offers
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipBoundOfferDisplay_offers_get(this.swigCPtr);
			NormalizedOffersVector result = (intPtr == IntPtr.Zero) ? null : new NormalizedOffersVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipBoundOfferDisplay_offers_set(this.swigCPtr, NormalizedOffersVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06002F6D RID: 12141 RVA: 0x0003CF11 File Offset: 0x0003B111
	public bool ParseFromString(string body)
	{
		bool result = MothershipApiPINVOKE.MothershipBoundOfferDisplay_ParseFromString(this.swigCPtr, body);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F6E RID: 12142 RVA: 0x0003CF2C File Offset: 0x0003B12C
	public MothershipBoundOfferDisplay() : this(MothershipApiPINVOKE.new_MothershipBoundOfferDisplay(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000394 RID: 916
	private HandleRef swigCPtr;

	// Token: 0x04000395 RID: 917
	protected bool swigCMemOwn;
}
