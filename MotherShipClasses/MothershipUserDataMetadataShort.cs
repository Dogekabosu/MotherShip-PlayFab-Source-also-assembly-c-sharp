using System;
using System.Runtime.InteropServices;

// Token: 0x020001C6 RID: 454
public class MothershipUserDataMetadataShort : IDisposable
{
	// Token: 0x060033A0 RID: 13216 RVA: 0x00046ABA File Offset: 0x00044CBA
	internal MothershipUserDataMetadataShort(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060033A1 RID: 13217 RVA: 0x00046AD6 File Offset: 0x00044CD6
	internal static HandleRef getCPtr(MothershipUserDataMetadataShort obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060033A2 RID: 13218 RVA: 0x00046AED File Offset: 0x00044CED
	internal static HandleRef swigRelease(MothershipUserDataMetadataShort obj)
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

	// Token: 0x060033A3 RID: 13219 RVA: 0x00046B24 File Offset: 0x00044D24
	~MothershipUserDataMetadataShort()
	{
		this.Dispose(false);
	}

	// Token: 0x060033A4 RID: 13220 RVA: 0x00046B54 File Offset: 0x00044D54
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060033A5 RID: 13221 RVA: 0x00046B64 File Offset: 0x00044D64
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipUserDataMetadataShort(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170003D1 RID: 977
	// (get) Token: 0x060033A7 RID: 13223 RVA: 0x00046BF7 File Offset: 0x00044DF7
	// (set) Token: 0x060033A6 RID: 13222 RVA: 0x00046BDC File Offset: 0x00044DDC
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataMetadataShort_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataMetadataShort_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003D2 RID: 978
	// (get) Token: 0x060033A9 RID: 13225 RVA: 0x00046C2C File Offset: 0x00044E2C
	// (set) Token: 0x060033A8 RID: 13224 RVA: 0x00046C11 File Offset: 0x00044E11
	public string key_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataMetadataShort_key_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataMetadataShort_key_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003D3 RID: 979
	// (get) Token: 0x060033AB RID: 13227 RVA: 0x00046C61 File Offset: 0x00044E61
	// (set) Token: 0x060033AA RID: 13226 RVA: 0x00046C46 File Offset: 0x00044E46
	public string key_permissions
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataMetadataShort_key_permissions_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataMetadataShort_key_permissions_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003D4 RID: 980
	// (get) Token: 0x060033AD RID: 13229 RVA: 0x00046C96 File Offset: 0x00044E96
	// (set) Token: 0x060033AC RID: 13228 RVA: 0x00046C7B File Offset: 0x00044E7B
	public string privacy_notes
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataMetadataShort_privacy_notes_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataMetadataShort_privacy_notes_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003D5 RID: 981
	// (get) Token: 0x060033AF RID: 13231 RVA: 0x00046CCB File Offset: 0x00044ECB
	// (set) Token: 0x060033AE RID: 13230 RVA: 0x00046CB0 File Offset: 0x00044EB0
	public string created_time
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataMetadataShort_created_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataMetadataShort_created_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003D6 RID: 982
	// (get) Token: 0x060033B1 RID: 13233 RVA: 0x00046D00 File Offset: 0x00044F00
	// (set) Token: 0x060033B0 RID: 13232 RVA: 0x00046CE5 File Offset: 0x00044EE5
	public string last_updated_time
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataMetadataShort_last_updated_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataMetadataShort_last_updated_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060033B2 RID: 13234 RVA: 0x00046D1A File Offset: 0x00044F1A
	public MothershipUserDataMetadataShort() : this(MothershipApiPINVOKE.new_MothershipUserDataMetadataShort(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000409 RID: 1033
	private HandleRef swigCPtr;

	// Token: 0x0400040A RID: 1034
	protected bool swigCMemOwn;
}
