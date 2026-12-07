using System;
using System.Runtime.InteropServices;

// Token: 0x020001AF RID: 431
public class MothershipPurchaseResult : IDisposable
{
	// Token: 0x060031B4 RID: 12724 RVA: 0x000423C4 File Offset: 0x000405C4
	internal MothershipPurchaseResult(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060031B5 RID: 12725 RVA: 0x000423E0 File Offset: 0x000405E0
	internal static HandleRef getCPtr(MothershipPurchaseResult obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060031B6 RID: 12726 RVA: 0x000423F7 File Offset: 0x000405F7
	internal static HandleRef swigRelease(MothershipPurchaseResult obj)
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

	// Token: 0x060031B7 RID: 12727 RVA: 0x00042430 File Offset: 0x00040630
	~MothershipPurchaseResult()
	{
		this.Dispose(false);
	}

	// Token: 0x060031B8 RID: 12728 RVA: 0x00042460 File Offset: 0x00040660
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060031B9 RID: 12729 RVA: 0x00042470 File Offset: 0x00040670
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipPurchaseResult(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000367 RID: 871
	// (get) Token: 0x060031BB RID: 12731 RVA: 0x00042503 File Offset: 0x00040703
	// (set) Token: 0x060031BA RID: 12730 RVA: 0x000424E8 File Offset: 0x000406E8
	public string inventory_entry_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPurchaseResult_inventory_entry_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseResult_inventory_entry_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000368 RID: 872
	// (get) Token: 0x060031BD RID: 12733 RVA: 0x00042538 File Offset: 0x00040738
	// (set) Token: 0x060031BC RID: 12732 RVA: 0x0004251D File Offset: 0x0004071D
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPurchaseResult_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseResult_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000369 RID: 873
	// (get) Token: 0x060031BF RID: 12735 RVA: 0x0004256D File Offset: 0x0004076D
	// (set) Token: 0x060031BE RID: 12734 RVA: 0x00042552 File Offset: 0x00040752
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPurchaseResult_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseResult_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700036A RID: 874
	// (get) Token: 0x060031C1 RID: 12737 RVA: 0x000425A2 File Offset: 0x000407A2
	// (set) Token: 0x060031C0 RID: 12736 RVA: 0x00042587 File Offset: 0x00040787
	public string mothership_player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPurchaseResult_mothership_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseResult_mothership_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700036B RID: 875
	// (get) Token: 0x060031C3 RID: 12739 RVA: 0x000425D7 File Offset: 0x000407D7
	// (set) Token: 0x060031C2 RID: 12738 RVA: 0x000425BC File Offset: 0x000407BC
	public string entitlement_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPurchaseResult_entitlement_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseResult_entitlement_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700036C RID: 876
	// (get) Token: 0x060031C5 RID: 12741 RVA: 0x0004260C File Offset: 0x0004080C
	// (set) Token: 0x060031C4 RID: 12740 RVA: 0x000425F1 File Offset: 0x000407F1
	public int quantity
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipPurchaseResult_quantity_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseResult_quantity_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700036D RID: 877
	// (get) Token: 0x060031C7 RID: 12743 RVA: 0x00042641 File Offset: 0x00040841
	// (set) Token: 0x060031C6 RID: 12742 RVA: 0x00042626 File Offset: 0x00040826
	public string most_recent_ledger_run
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPurchaseResult_most_recent_ledger_run_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseResult_most_recent_ledger_run_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700036E RID: 878
	// (get) Token: 0x060031C9 RID: 12745 RVA: 0x00042676 File Offset: 0x00040876
	// (set) Token: 0x060031C8 RID: 12744 RVA: 0x0004265B File Offset: 0x0004085B
	public string last_updated_at
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPurchaseResult_last_updated_at_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseResult_last_updated_at_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700036F RID: 879
	// (get) Token: 0x060031CB RID: 12747 RVA: 0x000426AB File Offset: 0x000408AB
	// (set) Token: 0x060031CA RID: 12746 RVA: 0x00042690 File Offset: 0x00040890
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPurchaseResult_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseResult_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000370 RID: 880
	// (get) Token: 0x060031CD RID: 12749 RVA: 0x000426E0 File Offset: 0x000408E0
	// (set) Token: 0x060031CC RID: 12748 RVA: 0x000426C5 File Offset: 0x000408C5
	public string in_game_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPurchaseResult_in_game_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseResult_in_game_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000371 RID: 881
	// (get) Token: 0x060031CF RID: 12751 RVA: 0x00042715 File Offset: 0x00040915
	// (set) Token: 0x060031CE RID: 12750 RVA: 0x000426FA File Offset: 0x000408FA
	public string display_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPurchaseResult_display_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseResult_display_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000372 RID: 882
	// (get) Token: 0x060031D1 RID: 12753 RVA: 0x0004274A File Offset: 0x0004094A
	// (set) Token: 0x060031D0 RID: 12752 RVA: 0x0004272F File Offset: 0x0004092F
	public string display_description
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPurchaseResult_display_description_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPurchaseResult_display_description_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060031D2 RID: 12754 RVA: 0x00042764 File Offset: 0x00040964
	public bool ParseFromString(string string_)
	{
		bool result = MothershipApiPINVOKE.MothershipPurchaseResult_ParseFromString(this.swigCPtr, string_);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060031D3 RID: 12755 RVA: 0x0004277F File Offset: 0x0004097F
	public MothershipPurchaseResult() : this(MothershipApiPINVOKE.new_MothershipPurchaseResult(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003E1 RID: 993
	private HandleRef swigCPtr;

	// Token: 0x040003E2 RID: 994
	protected bool swigCMemOwn;
}
