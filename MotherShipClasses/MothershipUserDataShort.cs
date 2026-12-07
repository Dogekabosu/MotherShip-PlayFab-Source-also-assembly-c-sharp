using System;
using System.Runtime.InteropServices;

// Token: 0x020001C7 RID: 455
public class MothershipUserDataShort : MothershipResponse
{
	// Token: 0x060033B3 RID: 13235 RVA: 0x00046D35 File Offset: 0x00044F35
	internal MothershipUserDataShort(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipUserDataShort_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060033B4 RID: 13236 RVA: 0x00046D51 File Offset: 0x00044F51
	internal static HandleRef getCPtr(MothershipUserDataShort obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060033B5 RID: 13237 RVA: 0x00046D68 File Offset: 0x00044F68
	internal static HandleRef swigRelease(MothershipUserDataShort obj)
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

	// Token: 0x060033B6 RID: 13238 RVA: 0x00046DA0 File Offset: 0x00044FA0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipUserDataShort(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170003D7 RID: 983
	// (get) Token: 0x060033B8 RID: 13240 RVA: 0x00046E3B File Offset: 0x0004503B
	// (set) Token: 0x060033B7 RID: 13239 RVA: 0x00046E20 File Offset: 0x00045020
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataShort_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataShort_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003D8 RID: 984
	// (get) Token: 0x060033BA RID: 13242 RVA: 0x00046E70 File Offset: 0x00045070
	// (set) Token: 0x060033B9 RID: 13241 RVA: 0x00046E55 File Offset: 0x00045055
	public string metadata_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataShort_metadata_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataShort_metadata_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003D9 RID: 985
	// (get) Token: 0x060033BC RID: 13244 RVA: 0x00046EA5 File Offset: 0x000450A5
	// (set) Token: 0x060033BB RID: 13243 RVA: 0x00046E8A File Offset: 0x0004508A
	public string key_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataShort_key_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataShort_key_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003DA RID: 986
	// (get) Token: 0x060033BE RID: 13246 RVA: 0x00046EDA File Offset: 0x000450DA
	// (set) Token: 0x060033BD RID: 13245 RVA: 0x00046EBF File Offset: 0x000450BF
	public string user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataShort_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataShort_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003DB RID: 987
	// (get) Token: 0x060033C0 RID: 13248 RVA: 0x00046F0F File Offset: 0x0004510F
	// (set) Token: 0x060033BF RID: 13247 RVA: 0x00046EF4 File Offset: 0x000450F4
	public int generation
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipUserDataShort_generation_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataShort_generation_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003DC RID: 988
	// (get) Token: 0x060033C2 RID: 13250 RVA: 0x00046F44 File Offset: 0x00045144
	// (set) Token: 0x060033C1 RID: 13249 RVA: 0x00046F29 File Offset: 0x00045129
	public string created_by
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataShort_created_by_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataShort_created_by_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003DD RID: 989
	// (get) Token: 0x060033C4 RID: 13252 RVA: 0x00046F79 File Offset: 0x00045179
	// (set) Token: 0x060033C3 RID: 13251 RVA: 0x00046F5E File Offset: 0x0004515E
	public string last_written_by
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataShort_last_written_by_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataShort_last_written_by_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003DE RID: 990
	// (get) Token: 0x060033C6 RID: 13254 RVA: 0x00046FAE File Offset: 0x000451AE
	// (set) Token: 0x060033C5 RID: 13253 RVA: 0x00046F93 File Offset: 0x00045193
	public string created_time
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataShort_created_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataShort_created_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003DF RID: 991
	// (get) Token: 0x060033C8 RID: 13256 RVA: 0x00046FE3 File Offset: 0x000451E3
	// (set) Token: 0x060033C7 RID: 13255 RVA: 0x00046FC8 File Offset: 0x000451C8
	public string last_updated_time
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserDataShort_last_updated_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserDataShort_last_updated_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060033C9 RID: 13257 RVA: 0x00046FFD File Offset: 0x000451FD
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipUserDataShort_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060033CA RID: 13258 RVA: 0x00047018 File Offset: 0x00045218
	public MothershipUserDataShort() : this(MothershipApiPINVOKE.new_MothershipUserDataShort(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400040B RID: 1035
	private HandleRef swigCPtr;
}
