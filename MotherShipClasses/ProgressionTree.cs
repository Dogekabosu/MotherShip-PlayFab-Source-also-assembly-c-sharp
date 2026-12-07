using System;
using System.Runtime.InteropServices;

// Token: 0x020001F1 RID: 497
public class ProgressionTree : IDisposable
{
	// Token: 0x0600379B RID: 14235 RVA: 0x00050443 File Offset: 0x0004E643
	internal ProgressionTree(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600379C RID: 14236 RVA: 0x0005045F File Offset: 0x0004E65F
	internal static HandleRef getCPtr(ProgressionTree obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600379D RID: 14237 RVA: 0x00050476 File Offset: 0x0004E676
	internal static HandleRef swigRelease(ProgressionTree obj)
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

	// Token: 0x0600379E RID: 14238 RVA: 0x000504B0 File Offset: 0x0004E6B0
	~ProgressionTree()
	{
		this.Dispose(false);
	}

	// Token: 0x0600379F RID: 14239 RVA: 0x000504E0 File Offset: 0x0004E6E0
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060037A0 RID: 14240 RVA: 0x000504F0 File Offset: 0x0004E6F0
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ProgressionTree(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000484 RID: 1156
	// (get) Token: 0x060037A2 RID: 14242 RVA: 0x00050583 File Offset: 0x0004E783
	// (set) Token: 0x060037A1 RID: 14241 RVA: 0x00050568 File Offset: 0x0004E768
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTree_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTree_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000485 RID: 1157
	// (get) Token: 0x060037A4 RID: 14244 RVA: 0x000505B8 File Offset: 0x0004E7B8
	// (set) Token: 0x060037A3 RID: 14243 RVA: 0x0005059D File Offset: 0x0004E79D
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTree_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTree_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000486 RID: 1158
	// (get) Token: 0x060037A6 RID: 14246 RVA: 0x000505ED File Offset: 0x0004E7ED
	// (set) Token: 0x060037A5 RID: 14245 RVA: 0x000505D2 File Offset: 0x0004E7D2
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTree_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTree_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000487 RID: 1159
	// (get) Token: 0x060037A8 RID: 14248 RVA: 0x00050622 File Offset: 0x0004E822
	// (set) Token: 0x060037A7 RID: 14247 RVA: 0x00050607 File Offset: 0x0004E807
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTree_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTree_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000488 RID: 1160
	// (get) Token: 0x060037AA RID: 14250 RVA: 0x00050657 File Offset: 0x0004E857
	// (set) Token: 0x060037A9 RID: 14249 RVA: 0x0005063C File Offset: 0x0004E83C
	public string track_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTree_track_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTree_track_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060037AB RID: 14251 RVA: 0x00050671 File Offset: 0x0004E871
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.ProgressionTree_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060037AC RID: 14252 RVA: 0x0005068C File Offset: 0x0004E88C
	public ProgressionTree() : this(MothershipApiPINVOKE.new_ProgressionTree(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400047D RID: 1149
	private HandleRef swigCPtr;

	// Token: 0x0400047E RID: 1150
	protected bool swigCMemOwn;
}
