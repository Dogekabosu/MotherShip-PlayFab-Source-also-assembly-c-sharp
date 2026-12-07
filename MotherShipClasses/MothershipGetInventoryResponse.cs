using System;
using System.Runtime.InteropServices;

// Token: 0x02000197 RID: 407
public class MothershipGetInventoryResponse : MothershipResponse
{
	// Token: 0x0600305D RID: 12381 RVA: 0x0003EF52 File Offset: 0x0003D152
	internal MothershipGetInventoryResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipGetInventoryResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600305E RID: 12382 RVA: 0x0003EF6E File Offset: 0x0003D16E
	internal static HandleRef getCPtr(MothershipGetInventoryResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600305F RID: 12383 RVA: 0x0003EF85 File Offset: 0x0003D185
	internal static HandleRef swigRelease(MothershipGetInventoryResponse obj)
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

	// Token: 0x06003060 RID: 12384 RVA: 0x0003EFBC File Offset: 0x0003D1BC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipGetInventoryResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700030E RID: 782
	// (get) Token: 0x06003062 RID: 12386 RVA: 0x0003F05C File Offset: 0x0003D25C
	// (set) Token: 0x06003061 RID: 12385 RVA: 0x0003F03C File Offset: 0x0003D23C
	public UserInventoryMap Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipGetInventoryResponse_Results_get(this.swigCPtr);
			UserInventoryMap result = (intPtr == IntPtr.Zero) ? null : new UserInventoryMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipGetInventoryResponse_Results_set(this.swigCPtr, UserInventoryMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003063 RID: 12387 RVA: 0x0003F099 File Offset: 0x0003D299
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipGetInventoryResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003064 RID: 12388 RVA: 0x0003F0B4 File Offset: 0x0003D2B4
	public static MothershipGetInventoryResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.MothershipGetInventoryResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		MothershipGetInventoryResponse result = (intPtr == IntPtr.Zero) ? null : new MothershipGetInventoryResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003065 RID: 12389 RVA: 0x0003F0F1 File Offset: 0x0003D2F1
	public MothershipGetInventoryResponse() : this(MothershipApiPINVOKE.new_MothershipGetInventoryResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003A4 RID: 932
	private HandleRef swigCPtr;
}
