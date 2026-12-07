using System;
using System.Runtime.InteropServices;

// Token: 0x0200026E RID: 622
public class TriggerDefinition : IDisposable
{
	// Token: 0x06003EF4 RID: 16116 RVA: 0x00063D33 File Offset: 0x00061F33
	internal TriggerDefinition(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003EF5 RID: 16117 RVA: 0x00063D4F File Offset: 0x00061F4F
	internal static HandleRef getCPtr(TriggerDefinition obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003EF6 RID: 16118 RVA: 0x00063D66 File Offset: 0x00061F66
	internal static HandleRef swigRelease(TriggerDefinition obj)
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

	// Token: 0x06003EF7 RID: 16119 RVA: 0x00063DA0 File Offset: 0x00061FA0
	~TriggerDefinition()
	{
		this.Dispose(false);
	}

	// Token: 0x06003EF8 RID: 16120 RVA: 0x00063DD0 File Offset: 0x00061FD0
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003EF9 RID: 16121 RVA: 0x00063DE0 File Offset: 0x00061FE0
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_TriggerDefinition(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170005A5 RID: 1445
	// (get) Token: 0x06003EFB RID: 16123 RVA: 0x00063E73 File Offset: 0x00062073
	// (set) Token: 0x06003EFA RID: 16122 RVA: 0x00063E58 File Offset: 0x00062058
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.TriggerDefinition_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TriggerDefinition_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005A6 RID: 1446
	// (get) Token: 0x06003EFD RID: 16125 RVA: 0x00063EA8 File Offset: 0x000620A8
	// (set) Token: 0x06003EFC RID: 16124 RVA: 0x00063E8D File Offset: 0x0006208D
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.TriggerDefinition_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TriggerDefinition_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005A7 RID: 1447
	// (get) Token: 0x06003EFF RID: 16127 RVA: 0x00063EDD File Offset: 0x000620DD
	// (set) Token: 0x06003EFE RID: 16126 RVA: 0x00063EC2 File Offset: 0x000620C2
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.TriggerDefinition_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TriggerDefinition_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005A8 RID: 1448
	// (get) Token: 0x06003F01 RID: 16129 RVA: 0x00063F12 File Offset: 0x00062112
	// (set) Token: 0x06003F00 RID: 16128 RVA: 0x00063EF7 File Offset: 0x000620F7
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.TriggerDefinition_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TriggerDefinition_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005A9 RID: 1449
	// (get) Token: 0x06003F03 RID: 16131 RVA: 0x00063F47 File Offset: 0x00062147
	// (set) Token: 0x06003F02 RID: 16130 RVA: 0x00063F2C File Offset: 0x0006212C
	public string track_id
	{
		get
		{
			string result = MothershipApiPINVOKE.TriggerDefinition_track_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TriggerDefinition_track_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005AA RID: 1450
	// (get) Token: 0x06003F05 RID: 16133 RVA: 0x00063F7C File Offset: 0x0006217C
	// (set) Token: 0x06003F04 RID: 16132 RVA: 0x00063F61 File Offset: 0x00062161
	public string transaction_id
	{
		get
		{
			string result = MothershipApiPINVOKE.TriggerDefinition_transaction_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TriggerDefinition_transaction_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005AB RID: 1451
	// (get) Token: 0x06003F07 RID: 16135 RVA: 0x00063FB1 File Offset: 0x000621B1
	// (set) Token: 0x06003F06 RID: 16134 RVA: 0x00063F96 File Offset: 0x00062196
	public string prerequisite_entitlement_id
	{
		get
		{
			string result = MothershipApiPINVOKE.TriggerDefinition_prerequisite_entitlement_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TriggerDefinition_prerequisite_entitlement_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005AC RID: 1452
	// (get) Token: 0x06003F09 RID: 16137 RVA: 0x00063FE6 File Offset: 0x000621E6
	// (set) Token: 0x06003F08 RID: 16136 RVA: 0x00063FCB File Offset: 0x000621CB
	public int progression_amount
	{
		get
		{
			int result = MothershipApiPINVOKE.TriggerDefinition_progression_amount_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TriggerDefinition_progression_amount_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003F0A RID: 16138 RVA: 0x00064000 File Offset: 0x00062200
	public bool ParseFromString(string string_)
	{
		bool result = MothershipApiPINVOKE.TriggerDefinition_ParseFromString(this.swigCPtr, string_);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003F0B RID: 16139 RVA: 0x0006401B File Offset: 0x0006221B
	public TriggerDefinition() : this(MothershipApiPINVOKE.new_TriggerDefinition(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400056B RID: 1387
	private HandleRef swigCPtr;

	// Token: 0x0400056C RID: 1388
	protected bool swigCMemOwn;
}
