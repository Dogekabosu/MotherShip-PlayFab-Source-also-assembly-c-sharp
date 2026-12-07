using System;
using System.Runtime.InteropServices;

// Token: 0x020001C1 RID: 449
public class MothershipTitleEnvDeployment : IDisposable
{
	// Token: 0x0600332E RID: 13102 RVA: 0x00045B2C File Offset: 0x00043D2C
	internal MothershipTitleEnvDeployment(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600332F RID: 13103 RVA: 0x00045B48 File Offset: 0x00043D48
	internal static HandleRef getCPtr(MothershipTitleEnvDeployment obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003330 RID: 13104 RVA: 0x00045B5F File Offset: 0x00043D5F
	internal static HandleRef swigRelease(MothershipTitleEnvDeployment obj)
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

	// Token: 0x06003331 RID: 13105 RVA: 0x00045B98 File Offset: 0x00043D98
	~MothershipTitleEnvDeployment()
	{
		this.Dispose(false);
	}

	// Token: 0x06003332 RID: 13106 RVA: 0x00045BC8 File Offset: 0x00043DC8
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003333 RID: 13107 RVA: 0x00045BD8 File Offset: 0x00043DD8
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipTitleEnvDeployment(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170003AA RID: 938
	// (get) Token: 0x06003335 RID: 13109 RVA: 0x00045C6B File Offset: 0x00043E6B
	// (set) Token: 0x06003334 RID: 13108 RVA: 0x00045C50 File Offset: 0x00043E50
	public string deployment_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTitleEnvDeployment_deployment_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleEnvDeployment_deployment_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003AB RID: 939
	// (get) Token: 0x06003337 RID: 13111 RVA: 0x00045CA0 File Offset: 0x00043EA0
	// (set) Token: 0x06003336 RID: 13110 RVA: 0x00045C85 File Offset: 0x00043E85
	public string deployment_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTitleEnvDeployment_deployment_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleEnvDeployment_deployment_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003AC RID: 940
	// (get) Token: 0x06003339 RID: 13113 RVA: 0x00045CD5 File Offset: 0x00043ED5
	// (set) Token: 0x06003338 RID: 13112 RVA: 0x00045CBA File Offset: 0x00043EBA
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTitleEnvDeployment_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleEnvDeployment_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003AD RID: 941
	// (get) Token: 0x0600333B RID: 13115 RVA: 0x00045D0A File Offset: 0x00043F0A
	// (set) Token: 0x0600333A RID: 13114 RVA: 0x00045CEF File Offset: 0x00043EEF
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTitleEnvDeployment_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleEnvDeployment_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003AE RID: 942
	// (get) Token: 0x0600333D RID: 13117 RVA: 0x00045D44 File Offset: 0x00043F44
	// (set) Token: 0x0600333C RID: 13116 RVA: 0x00045D24 File Offset: 0x00043F24
	public StringVector required_player_tags
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipTitleEnvDeployment_required_player_tags_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleEnvDeployment_required_player_tags_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600333E RID: 13118 RVA: 0x00045D81 File Offset: 0x00043F81
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipTitleEnvDeployment_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600333F RID: 13119 RVA: 0x00045D9C File Offset: 0x00043F9C
	public MothershipTitleEnvDeployment() : this(MothershipApiPINVOKE.new_MothershipTitleEnvDeployment(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000401 RID: 1025
	private HandleRef swigCPtr;

	// Token: 0x04000402 RID: 1026
	protected bool swigCMemOwn;
}
