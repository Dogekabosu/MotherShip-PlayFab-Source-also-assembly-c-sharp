using System;
using System.Runtime.InteropServices;

// Token: 0x020001B3 RID: 435
public class MothershipReportData : MothershipResponse
{
	// Token: 0x060031EC RID: 12780 RVA: 0x00042CD9 File Offset: 0x00040ED9
	internal MothershipReportData(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipReportData_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060031ED RID: 12781 RVA: 0x00042CF5 File Offset: 0x00040EF5
	internal static HandleRef getCPtr(MothershipReportData obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060031EE RID: 12782 RVA: 0x00042D0C File Offset: 0x00040F0C
	internal static HandleRef swigRelease(MothershipReportData obj)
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

	// Token: 0x060031EF RID: 12783 RVA: 0x00042D44 File Offset: 0x00040F44
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipReportData(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000374 RID: 884
	// (get) Token: 0x060031F1 RID: 12785 RVA: 0x00042DDF File Offset: 0x00040FDF
	// (set) Token: 0x060031F0 RID: 12784 RVA: 0x00042DC4 File Offset: 0x00040FC4
	public string report_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipReportData_report_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipReportData_report_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000375 RID: 885
	// (get) Token: 0x060031F3 RID: 12787 RVA: 0x00042E14 File Offset: 0x00041014
	// (set) Token: 0x060031F2 RID: 12786 RVA: 0x00042DF9 File Offset: 0x00040FF9
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipReportData_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipReportData_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000376 RID: 886
	// (get) Token: 0x060031F5 RID: 12789 RVA: 0x00042E49 File Offset: 0x00041049
	// (set) Token: 0x060031F4 RID: 12788 RVA: 0x00042E2E File Offset: 0x0004102E
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipReportData_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipReportData_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000377 RID: 887
	// (get) Token: 0x060031F7 RID: 12791 RVA: 0x00042E7E File Offset: 0x0004107E
	// (set) Token: 0x060031F6 RID: 12790 RVA: 0x00042E63 File Offset: 0x00041063
	public string created_at
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipReportData_created_at_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipReportData_created_at_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000378 RID: 888
	// (get) Token: 0x060031F9 RID: 12793 RVA: 0x00042EB3 File Offset: 0x000410B3
	// (set) Token: 0x060031F8 RID: 12792 RVA: 0x00042E98 File Offset: 0x00041098
	public string updated_at
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipReportData_updated_at_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipReportData_updated_at_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000379 RID: 889
	// (get) Token: 0x060031FB RID: 12795 RVA: 0x00042EE8 File Offset: 0x000410E8
	// (set) Token: 0x060031FA RID: 12794 RVA: 0x00042ECD File Offset: 0x000410CD
	public string reporting_user
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipReportData_reporting_user_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipReportData_reporting_user_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700037A RID: 890
	// (get) Token: 0x060031FD RID: 12797 RVA: 0x00042F1D File Offset: 0x0004111D
	// (set) Token: 0x060031FC RID: 12796 RVA: 0x00042F02 File Offset: 0x00041102
	public string reported_user
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipReportData_reported_user_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipReportData_reported_user_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700037B RID: 891
	// (get) Token: 0x060031FF RID: 12799 RVA: 0x00042F52 File Offset: 0x00041152
	// (set) Token: 0x060031FE RID: 12798 RVA: 0x00042F37 File Offset: 0x00041137
	public int category
	{
		get
		{
			int result = MothershipApiPINVOKE.MothershipReportData_category_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipReportData_category_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700037C RID: 892
	// (get) Token: 0x06003201 RID: 12801 RVA: 0x00042F87 File Offset: 0x00041187
	// (set) Token: 0x06003200 RID: 12800 RVA: 0x00042F6C File Offset: 0x0004116C
	public string platform
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipReportData_platform_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipReportData_platform_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700037D RID: 893
	// (get) Token: 0x06003203 RID: 12803 RVA: 0x00042FBC File Offset: 0x000411BC
	// (set) Token: 0x06003202 RID: 12802 RVA: 0x00042FA1 File Offset: 0x000411A1
	public bool modded_client
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipReportData_modded_client_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipReportData_modded_client_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700037E RID: 894
	// (get) Token: 0x06003205 RID: 12805 RVA: 0x00042FF1 File Offset: 0x000411F1
	// (set) Token: 0x06003204 RID: 12804 RVA: 0x00042FD6 File Offset: 0x000411D6
	public string metadata
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipReportData_metadata_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipReportData_metadata_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700037F RID: 895
	// (get) Token: 0x06003207 RID: 12807 RVA: 0x00043026 File Offset: 0x00041226
	// (set) Token: 0x06003206 RID: 12806 RVA: 0x0004300B File Offset: 0x0004120B
	public string ban_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipReportData_ban_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipReportData_ban_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003208 RID: 12808 RVA: 0x00043040 File Offset: 0x00041240
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipReportData_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003209 RID: 12809 RVA: 0x0004305B File Offset: 0x0004125B
	public MothershipReportData() : this(MothershipApiPINVOKE.new_MothershipReportData(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003E9 RID: 1001
	private HandleRef swigCPtr;
}
