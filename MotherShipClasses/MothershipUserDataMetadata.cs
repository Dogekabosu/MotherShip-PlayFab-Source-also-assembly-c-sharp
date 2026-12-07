using System;
using System.Runtime.InteropServices;

// Token: 0x020001C5 RID: 453
public class MothershipUserDataMetadata : MothershipResponse
{
	// Token: 0x0600338A RID: 13194 RVA: 0x000467F0 File Offset: 0x000449F0
	internal MothershipUserDataMetadata(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipUserDataMetadata_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600338B RID: 13195 RVA: 0x0004680C File Offset: 0x00044A0C
	internal static HandleRef getCPtr(MothershipUserDataMetadata obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600338C RID: 13196 RVA: 0x00046823 File Offset: 0x00044A23
	internal static HandleRef swigRelease(MothershipUserDataMetadata obj)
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

	// Token: 0x0600338D RID: 13197 RVA: 0x0004685C File Offset: 0x00044A5C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipUserDataMetadata(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170003C9 RID: 969
	// (get) Token: 0x0600338F RID: 13199 RVA: 0x000468F7 File Offset: 0x00044AF7
	// (set) Token: 0x0600338E RID: 13198 RVA: 0x000468DC File Offset: 0x00044ADC
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataMetadata_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataMetadata_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003CA RID: 970
	// (get) Token: 0x06003391 RID: 13201 RVA: 0x0004692C File Offset: 0x00044B2C
	// (set) Token: 0x06003390 RID: 13200 RVA: 0x00046911 File Offset: 0x00044B11
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataMetadata_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataMetadata_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003CB RID: 971
	// (get) Token: 0x06003393 RID: 13203 RVA: 0x00046961 File Offset: 0x00044B61
	// (set) Token: 0x06003392 RID: 13202 RVA: 0x00046946 File Offset: 0x00044B46
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataMetadata_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataMetadata_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003CC RID: 972
	// (get) Token: 0x06003395 RID: 13205 RVA: 0x00046996 File Offset: 0x00044B96
	// (set) Token: 0x06003394 RID: 13204 RVA: 0x0004697B File Offset: 0x00044B7B
	public string key_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataMetadata_key_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataMetadata_key_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003CD RID: 973
	// (get) Token: 0x06003397 RID: 13207 RVA: 0x000469CB File Offset: 0x00044BCB
	// (set) Token: 0x06003396 RID: 13206 RVA: 0x000469B0 File Offset: 0x00044BB0
	public string key_permissions
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataMetadata_key_permissions_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataMetadata_key_permissions_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003CE RID: 974
	// (get) Token: 0x06003399 RID: 13209 RVA: 0x00046A00 File Offset: 0x00044C00
	// (set) Token: 0x06003398 RID: 13208 RVA: 0x000469E5 File Offset: 0x00044BE5
	public string privacy_notes
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataMetadata_privacy_notes_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataMetadata_privacy_notes_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003CF RID: 975
	// (get) Token: 0x0600339B RID: 13211 RVA: 0x00046A35 File Offset: 0x00044C35
	// (set) Token: 0x0600339A RID: 13210 RVA: 0x00046A1A File Offset: 0x00044C1A
	public string created_time
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataMetadata_created_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataMetadata_created_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003D0 RID: 976
	// (get) Token: 0x0600339D RID: 13213 RVA: 0x00046A6A File Offset: 0x00044C6A
	// (set) Token: 0x0600339C RID: 13212 RVA: 0x00046A4F File Offset: 0x00044C4F
	public string last_updated_time
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataMetadata_last_updated_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataMetadata_last_updated_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600339E RID: 13214 RVA: 0x00046A84 File Offset: 0x00044C84
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipUserDataMetadata_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600339F RID: 13215 RVA: 0x00046A9F File Offset: 0x00044C9F
	public MothershipUserDataMetadata() : this(MothershipApiPINVOKE.new_MothershipUserDataMetadata(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000408 RID: 1032
	private HandleRef swigCPtr;
}
