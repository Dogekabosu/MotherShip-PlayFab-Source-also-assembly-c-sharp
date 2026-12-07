using System;
using System.Runtime.InteropServices;

// Token: 0x020002AC RID: 684
public class UpdateSharedGroupDataRequest : MothershipRequestShared
{
	// Token: 0x0600418B RID: 16779 RVA: 0x0006BD7F File Offset: 0x00069F7F
	internal UpdateSharedGroupDataRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateSharedGroupDataRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600418C RID: 16780 RVA: 0x0006BD9B File Offset: 0x00069F9B
	internal static HandleRef getCPtr(UpdateSharedGroupDataRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600418D RID: 16781 RVA: 0x0006BDB2 File Offset: 0x00069FB2
	internal static HandleRef swigRelease(UpdateSharedGroupDataRequest obj)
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

	// Token: 0x0600418E RID: 16782 RVA: 0x0006BDEC File Offset: 0x00069FEC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateSharedGroupDataRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700060B RID: 1547
	// (get) Token: 0x06004190 RID: 16784 RVA: 0x0006BE87 File Offset: 0x0006A087
	// (set) Token: 0x0600418F RID: 16783 RVA: 0x0006BE6C File Offset: 0x0006A06C
	public string sharedGroupId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateSharedGroupDataRequest_sharedGroupId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateSharedGroupDataRequest_sharedGroupId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700060C RID: 1548
	// (get) Token: 0x06004192 RID: 16786 RVA: 0x0006BEC4 File Offset: 0x0006A0C4
	// (set) Token: 0x06004191 RID: 16785 RVA: 0x0006BEA1 File Offset: 0x0006A0A1
	public StringKeyValueMap customTags
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateSharedGroupDataRequest_customTags_get(this.swigCPtr);
			StringKeyValueMap result = (intPtr == IntPtr.Zero) ? null : new StringKeyValueMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateSharedGroupDataRequest_customTags_set(this.swigCPtr, StringKeyValueMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700060D RID: 1549
	// (get) Token: 0x06004194 RID: 16788 RVA: 0x0006BF24 File Offset: 0x0006A124
	// (set) Token: 0x06004193 RID: 16787 RVA: 0x0006BF01 File Offset: 0x0006A101
	public StringKeyValueMap data
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateSharedGroupDataRequest_data_get(this.swigCPtr);
			StringKeyValueMap result = (intPtr == IntPtr.Zero) ? null : new StringKeyValueMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateSharedGroupDataRequest_data_set(this.swigCPtr, StringKeyValueMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700060E RID: 1550
	// (get) Token: 0x06004196 RID: 16790 RVA: 0x0006BF84 File Offset: 0x0006A184
	// (set) Token: 0x06004195 RID: 16789 RVA: 0x0006BF61 File Offset: 0x0006A161
	public StringVector keysToRemove
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateSharedGroupDataRequest_keysToRemove_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateSharedGroupDataRequest_keysToRemove_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700060F RID: 1551
	// (get) Token: 0x06004198 RID: 16792 RVA: 0x0006BFDC File Offset: 0x0006A1DC
	// (set) Token: 0x06004197 RID: 16791 RVA: 0x0006BFC1 File Offset: 0x0006A1C1
	public string permission
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateSharedGroupDataRequest_permission_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateSharedGroupDataRequest_permission_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06004199 RID: 16793 RVA: 0x0006BFF6 File Offset: 0x0006A1F6
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateSharedGroupDataRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600419A RID: 16794 RVA: 0x0006C016 File Offset: 0x0006A216
	public UpdateSharedGroupDataRequest() : this(MothershipApiPINVOKE.new_UpdateSharedGroupDataRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005E9 RID: 1513
	private HandleRef swigCPtr;
}
