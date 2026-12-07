using System;
using System.Runtime.InteropServices;

// Token: 0x02000253 RID: 595
public class SubscriptionPlatformAndSku : IDisposable
{
	// Token: 0x06003CFB RID: 15611 RVA: 0x0005F5B3 File Offset: 0x0005D7B3
	internal SubscriptionPlatformAndSku(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003CFC RID: 15612 RVA: 0x0005F5CF File Offset: 0x0005D7CF
	internal static HandleRef getCPtr(SubscriptionPlatformAndSku obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003CFD RID: 15613 RVA: 0x0005F5E6 File Offset: 0x0005D7E6
	internal static HandleRef swigRelease(SubscriptionPlatformAndSku obj)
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

	// Token: 0x06003CFE RID: 15614 RVA: 0x0005F620 File Offset: 0x0005D820
	~SubscriptionPlatformAndSku()
	{
		this.Dispose(false);
	}

	// Token: 0x06003CFF RID: 15615 RVA: 0x0005F650 File Offset: 0x0005D850
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003D00 RID: 15616 RVA: 0x0005F660 File Offset: 0x0005D860
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SubscriptionPlatformAndSku(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000560 RID: 1376
	// (get) Token: 0x06003D02 RID: 15618 RVA: 0x0005F6F3 File Offset: 0x0005D8F3
	// (set) Token: 0x06003D01 RID: 15617 RVA: 0x0005F6D8 File Offset: 0x0005D8D8
	public string Platform
	{
		get
		{
			string result = MothershipApiPINVOKE.SubscriptionPlatformAndSku_Platform_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SubscriptionPlatformAndSku_Platform_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000561 RID: 1377
	// (get) Token: 0x06003D04 RID: 15620 RVA: 0x0005F728 File Offset: 0x0005D928
	// (set) Token: 0x06003D03 RID: 15619 RVA: 0x0005F70D File Offset: 0x0005D90D
	public string Sku
	{
		get
		{
			string result = MothershipApiPINVOKE.SubscriptionPlatformAndSku_Sku_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SubscriptionPlatformAndSku_Sku_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003D05 RID: 15621 RVA: 0x0005F742 File Offset: 0x0005D942
	public new string ToString()
	{
		string result = MothershipApiPINVOKE.SubscriptionPlatformAndSku_ToString(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D06 RID: 15622 RVA: 0x0005F75C File Offset: 0x0005D95C
	public SubscriptionPlatformAndSku() : this(MothershipApiPINVOKE.new_SubscriptionPlatformAndSku(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000546 RID: 1350
	private HandleRef swigCPtr;

	// Token: 0x04000547 RID: 1351
	protected bool swigCMemOwn;
}
