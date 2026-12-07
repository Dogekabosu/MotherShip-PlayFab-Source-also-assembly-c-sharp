using System;
using System.Runtime.InteropServices;

// Token: 0x020001BF RID: 447
public class MothershipTitleData : MothershipResponse
{
	// Token: 0x06003310 RID: 13072 RVA: 0x0004570D File Offset: 0x0004390D
	internal MothershipTitleData(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipTitleData_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003311 RID: 13073 RVA: 0x00045729 File Offset: 0x00043929
	internal static HandleRef getCPtr(MothershipTitleData obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003312 RID: 13074 RVA: 0x00045740 File Offset: 0x00043940
	internal static HandleRef swigRelease(MothershipTitleData obj)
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

	// Token: 0x06003313 RID: 13075 RVA: 0x00045778 File Offset: 0x00043978
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipTitleData(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170003A1 RID: 929
	// (get) Token: 0x06003315 RID: 13077 RVA: 0x00045813 File Offset: 0x00043A13
	// (set) Token: 0x06003314 RID: 13076 RVA: 0x000457F8 File Offset: 0x000439F8
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTitleData_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleData_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003A2 RID: 930
	// (get) Token: 0x06003317 RID: 13079 RVA: 0x00045848 File Offset: 0x00043A48
	// (set) Token: 0x06003316 RID: 13078 RVA: 0x0004582D File Offset: 0x00043A2D
	public string deployment_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTitleData_deployment_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleData_deployment_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003A3 RID: 931
	// (get) Token: 0x06003319 RID: 13081 RVA: 0x0004587D File Offset: 0x00043A7D
	// (set) Token: 0x06003318 RID: 13080 RVA: 0x00045862 File Offset: 0x00043A62
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTitleData_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleData_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003A4 RID: 932
	// (get) Token: 0x0600331B RID: 13083 RVA: 0x000458B2 File Offset: 0x00043AB2
	// (set) Token: 0x0600331A RID: 13082 RVA: 0x00045897 File Offset: 0x00043A97
	public string updated_at
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTitleData_updated_at_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleData_updated_at_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003A5 RID: 933
	// (get) Token: 0x0600331D RID: 13085 RVA: 0x000458E7 File Offset: 0x00043AE7
	// (set) Token: 0x0600331C RID: 13084 RVA: 0x000458CC File Offset: 0x00043ACC
	public string key
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTitleData_key_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleData_key_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003A6 RID: 934
	// (get) Token: 0x0600331F RID: 13087 RVA: 0x0004591C File Offset: 0x00043B1C
	// (set) Token: 0x0600331E RID: 13086 RVA: 0x00045901 File Offset: 0x00043B01
	public string data
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTitleData_data_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleData_data_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003A7 RID: 935
	// (get) Token: 0x06003321 RID: 13089 RVA: 0x00045951 File Offset: 0x00043B51
	// (set) Token: 0x06003320 RID: 13088 RVA: 0x00045936 File Offset: 0x00043B36
	public bool server_only
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipTitleData_server_only_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleData_server_only_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003322 RID: 13090 RVA: 0x0004596B File Offset: 0x00043B6B
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipTitleData_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003323 RID: 13091 RVA: 0x00045986 File Offset: 0x00043B86
	public MothershipTitleData() : this(MothershipApiPINVOKE.new_MothershipTitleData(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003FF RID: 1023
	private HandleRef swigCPtr;
}
