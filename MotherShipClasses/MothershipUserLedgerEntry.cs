using System;
using System.Runtime.InteropServices;

// Token: 0x020001C8 RID: 456
public class MothershipUserLedgerEntry : IDisposable
{
	// Token: 0x060033CB RID: 13259 RVA: 0x00047033 File Offset: 0x00045233
	internal MothershipUserLedgerEntry(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060033CC RID: 13260 RVA: 0x0004704F File Offset: 0x0004524F
	internal static HandleRef getCPtr(MothershipUserLedgerEntry obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060033CD RID: 13261 RVA: 0x00047066 File Offset: 0x00045266
	internal static HandleRef swigRelease(MothershipUserLedgerEntry obj)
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

	// Token: 0x060033CE RID: 13262 RVA: 0x000470A0 File Offset: 0x000452A0
	~MothershipUserLedgerEntry()
	{
		this.Dispose(false);
	}

	// Token: 0x060033CF RID: 13263 RVA: 0x000470D0 File Offset: 0x000452D0
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060033D0 RID: 13264 RVA: 0x000470E0 File Offset: 0x000452E0
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipUserLedgerEntry(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170003E0 RID: 992
	// (get) Token: 0x060033D2 RID: 13266 RVA: 0x00047173 File Offset: 0x00045373
	// (set) Token: 0x060033D1 RID: 13265 RVA: 0x00047158 File Offset: 0x00045358
	public string ledger_entry_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserLedgerEntry_ledger_entry_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserLedgerEntry_ledger_entry_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003E1 RID: 993
	// (get) Token: 0x060033D4 RID: 13268 RVA: 0x000471A8 File Offset: 0x000453A8
	// (set) Token: 0x060033D3 RID: 13267 RVA: 0x0004718D File Offset: 0x0004538D
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserLedgerEntry_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserLedgerEntry_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003E2 RID: 994
	// (get) Token: 0x060033D6 RID: 13270 RVA: 0x000471DD File Offset: 0x000453DD
	// (set) Token: 0x060033D5 RID: 13269 RVA: 0x000471C2 File Offset: 0x000453C2
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserLedgerEntry_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserLedgerEntry_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003E3 RID: 995
	// (get) Token: 0x060033D8 RID: 13272 RVA: 0x00047212 File Offset: 0x00045412
	// (set) Token: 0x060033D7 RID: 13271 RVA: 0x000471F7 File Offset: 0x000453F7
	public string mothership_player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserLedgerEntry_mothership_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserLedgerEntry_mothership_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003E4 RID: 996
	// (get) Token: 0x060033DA RID: 13274 RVA: 0x00047247 File Offset: 0x00045447
	// (set) Token: 0x060033D9 RID: 13273 RVA: 0x0004722C File Offset: 0x0004542C
	public string entitlement_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserLedgerEntry_entitlement_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserLedgerEntry_entitlement_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003E5 RID: 997
	// (get) Token: 0x060033DC RID: 13276 RVA: 0x0004727C File Offset: 0x0004547C
	// (set) Token: 0x060033DB RID: 13275 RVA: 0x00047261 File Offset: 0x00045461
	public int previous_quantity
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipUserLedgerEntry_previous_quantity_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserLedgerEntry_previous_quantity_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003E6 RID: 998
	// (get) Token: 0x060033DE RID: 13278 RVA: 0x000472B1 File Offset: 0x000454B1
	// (set) Token: 0x060033DD RID: 13277 RVA: 0x00047296 File Offset: 0x00045496
	public int new_quantity
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipUserLedgerEntry_new_quantity_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserLedgerEntry_new_quantity_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003E7 RID: 999
	// (get) Token: 0x060033E0 RID: 13280 RVA: 0x000472E6 File Offset: 0x000454E6
	// (set) Token: 0x060033DF RID: 13279 RVA: 0x000472CB File Offset: 0x000454CB
	public string transaction_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserLedgerEntry_transaction_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserLedgerEntry_transaction_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003E8 RID: 1000
	// (get) Token: 0x060033E2 RID: 13282 RVA: 0x0004731B File Offset: 0x0004551B
	// (set) Token: 0x060033E1 RID: 13281 RVA: 0x00047300 File Offset: 0x00045500
	public string offer_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserLedgerEntry_offer_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserLedgerEntry_offer_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003E9 RID: 1001
	// (get) Token: 0x060033E4 RID: 13284 RVA: 0x00047350 File Offset: 0x00045550
	// (set) Token: 0x060033E3 RID: 13283 RVA: 0x00047335 File Offset: 0x00045535
	public string run_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserLedgerEntry_run_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserLedgerEntry_run_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003EA RID: 1002
	// (get) Token: 0x060033E6 RID: 13286 RVA: 0x00047385 File Offset: 0x00045585
	// (set) Token: 0x060033E5 RID: 13285 RVA: 0x0004736A File Offset: 0x0004556A
	public string timestamp
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipUserLedgerEntry_timestamp_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipUserLedgerEntry_timestamp_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060033E7 RID: 13287 RVA: 0x0004739F File Offset: 0x0004559F
	public bool ParseFromString(string string_)
	{
		bool result = MothershipApiPINVOKE.MothershipUserLedgerEntry_ParseFromString(this.swigCPtr, string_);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060033E8 RID: 13288 RVA: 0x000473BA File Offset: 0x000455BA
	public MothershipUserLedgerEntry() : this(MothershipApiPINVOKE.new_MothershipUserLedgerEntry(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400040C RID: 1036
	private HandleRef swigCPtr;

	// Token: 0x0400040D RID: 1037
	protected bool swigCMemOwn;
}
