using System;
using System.Runtime.InteropServices;

// Token: 0x020001C0 RID: 448
public class MothershipTitleDataShort : MothershipResponse
{
	// Token: 0x06003324 RID: 13092 RVA: 0x000459A1 File Offset: 0x00043BA1
	internal MothershipTitleDataShort(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipTitleDataShort_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003325 RID: 13093 RVA: 0x000459BD File Offset: 0x00043BBD
	internal static HandleRef getCPtr(MothershipTitleDataShort obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003326 RID: 13094 RVA: 0x000459D4 File Offset: 0x00043BD4
	internal static HandleRef swigRelease(MothershipTitleDataShort obj)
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

	// Token: 0x06003327 RID: 13095 RVA: 0x00045A0C File Offset: 0x00043C0C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipTitleDataShort(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170003A8 RID: 936
	// (get) Token: 0x06003329 RID: 13097 RVA: 0x00045AA7 File Offset: 0x00043CA7
	// (set) Token: 0x06003328 RID: 13096 RVA: 0x00045A8C File Offset: 0x00043C8C
	public string key
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTitleDataShort_key_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleDataShort_key_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003A9 RID: 937
	// (get) Token: 0x0600332B RID: 13099 RVA: 0x00045ADC File Offset: 0x00043CDC
	// (set) Token: 0x0600332A RID: 13098 RVA: 0x00045AC1 File Offset: 0x00043CC1
	public string data
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTitleDataShort_data_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleDataShort_data_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600332C RID: 13100 RVA: 0x00045AF6 File Offset: 0x00043CF6
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipTitleDataShort_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600332D RID: 13101 RVA: 0x00045B11 File Offset: 0x00043D11
	public MothershipTitleDataShort() : this(MothershipApiPINVOKE.new_MothershipTitleDataShort(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000400 RID: 1024
	private HandleRef swigCPtr;
}
