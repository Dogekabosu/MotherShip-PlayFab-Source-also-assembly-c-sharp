using System;
using System.Runtime.InteropServices;

// Token: 0x020001A4 RID: 420
public class MothershipInventoryItemSummary : IDisposable
{
	// Token: 0x060030F6 RID: 12534 RVA: 0x000407BC File Offset: 0x0003E9BC
	internal MothershipInventoryItemSummary(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060030F7 RID: 12535 RVA: 0x000407D8 File Offset: 0x0003E9D8
	internal static HandleRef getCPtr(MothershipInventoryItemSummary obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060030F8 RID: 12536 RVA: 0x000407EF File Offset: 0x0003E9EF
	internal static HandleRef swigRelease(MothershipInventoryItemSummary obj)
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

	// Token: 0x060030F9 RID: 12537 RVA: 0x00040828 File Offset: 0x0003EA28
	~MothershipInventoryItemSummary()
	{
		this.Dispose(false);
	}

	// Token: 0x060030FA RID: 12538 RVA: 0x00040858 File Offset: 0x0003EA58
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060030FB RID: 12539 RVA: 0x00040868 File Offset: 0x0003EA68
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipInventoryItemSummary(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000330 RID: 816
	// (get) Token: 0x060030FD RID: 12541 RVA: 0x000408FB File Offset: 0x0003EAFB
	// (set) Token: 0x060030FC RID: 12540 RVA: 0x000408E0 File Offset: 0x0003EAE0
	public string entitlement_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipInventoryItemSummary_entitlement_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipInventoryItemSummary_entitlement_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000331 RID: 817
	// (get) Token: 0x060030FF RID: 12543 RVA: 0x00040930 File Offset: 0x0003EB30
	// (set) Token: 0x060030FE RID: 12542 RVA: 0x00040915 File Offset: 0x0003EB15
	public string in_game_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipInventoryItemSummary_in_game_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipInventoryItemSummary_in_game_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000332 RID: 818
	// (get) Token: 0x06003101 RID: 12545 RVA: 0x00040965 File Offset: 0x0003EB65
	// (set) Token: 0x06003100 RID: 12544 RVA: 0x0004094A File Offset: 0x0003EB4A
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipInventoryItemSummary_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipInventoryItemSummary_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000333 RID: 819
	// (get) Token: 0x06003103 RID: 12547 RVA: 0x0004099A File Offset: 0x0003EB9A
	// (set) Token: 0x06003102 RID: 12546 RVA: 0x0004097F File Offset: 0x0003EB7F
	public string display_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipInventoryItemSummary_display_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipInventoryItemSummary_display_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000334 RID: 820
	// (get) Token: 0x06003105 RID: 12549 RVA: 0x000409CF File Offset: 0x0003EBCF
	// (set) Token: 0x06003104 RID: 12548 RVA: 0x000409B4 File Offset: 0x0003EBB4
	public string display_description
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipInventoryItemSummary_display_description_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipInventoryItemSummary_display_description_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000335 RID: 821
	// (get) Token: 0x06003107 RID: 12551 RVA: 0x00040A04 File Offset: 0x0003EC04
	// (set) Token: 0x06003106 RID: 12550 RVA: 0x000409E9 File Offset: 0x0003EBE9
	public int quantity
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipInventoryItemSummary_quantity_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipInventoryItemSummary_quantity_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003108 RID: 12552 RVA: 0x00040A1E File Offset: 0x0003EC1E
	public bool ParseFromString(string string_)
	{
		bool result = MothershipApiPINVOKE.MothershipInventoryItemSummary_ParseFromString(this.swigCPtr, string_);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003109 RID: 12553 RVA: 0x00040A39 File Offset: 0x0003EC39
	public MothershipInventoryItemSummary() : this(MothershipApiPINVOKE.new_MothershipInventoryItemSummary(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003BB RID: 955
	private HandleRef swigCPtr;

	// Token: 0x040003BC RID: 956
	protected bool swigCMemOwn;
}
