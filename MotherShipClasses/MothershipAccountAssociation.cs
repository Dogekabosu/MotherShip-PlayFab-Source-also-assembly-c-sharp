using System;
using System.Runtime.InteropServices;

// Token: 0x02000183 RID: 387
public class MothershipAccountAssociation : IDisposable
{
	// Token: 0x0600129F RID: 4767 RVA: 0x000395BB File Offset: 0x000377BB
	internal MothershipAccountAssociation(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060012A0 RID: 4768 RVA: 0x000395D7 File Offset: 0x000377D7
	internal static HandleRef getCPtr(MothershipAccountAssociation obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060012A1 RID: 4769 RVA: 0x000395EE File Offset: 0x000377EE
	internal static HandleRef swigRelease(MothershipAccountAssociation obj)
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

	// Token: 0x060012A2 RID: 4770 RVA: 0x00039628 File Offset: 0x00037828
	~MothershipAccountAssociation()
	{
		this.Dispose(false);
	}

	// Token: 0x060012A3 RID: 4771 RVA: 0x00039658 File Offset: 0x00037858
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060012A4 RID: 4772 RVA: 0x00039668 File Offset: 0x00037868
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipAccountAssociation(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170002A2 RID: 674
	// (get) Token: 0x060012A6 RID: 4774 RVA: 0x000396FB File Offset: 0x000378FB
	// (set) Token: 0x060012A5 RID: 4773 RVA: 0x000396E0 File Offset: 0x000378E0
	public string mothership_player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAccountAssociation_mothership_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAccountAssociation_mothership_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002A3 RID: 675
	// (get) Token: 0x060012A8 RID: 4776 RVA: 0x00039730 File Offset: 0x00037930
	// (set) Token: 0x060012A7 RID: 4775 RVA: 0x00039715 File Offset: 0x00037915
	public string association_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAccountAssociation_association_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAccountAssociation_association_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002A4 RID: 676
	// (get) Token: 0x060012AA RID: 4778 RVA: 0x00039765 File Offset: 0x00037965
	// (set) Token: 0x060012A9 RID: 4777 RVA: 0x0003974A File Offset: 0x0003794A
	public string external_service_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAccountAssociation_external_service_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAccountAssociation_external_service_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002A5 RID: 677
	// (get) Token: 0x060012AC RID: 4780 RVA: 0x0003979A File Offset: 0x0003799A
	// (set) Token: 0x060012AB RID: 4779 RVA: 0x0003977F File Offset: 0x0003797F
	public string external_service_user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAccountAssociation_external_service_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAccountAssociation_external_service_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002A6 RID: 678
	// (get) Token: 0x060012AE RID: 4782 RVA: 0x000397CF File Offset: 0x000379CF
	// (set) Token: 0x060012AD RID: 4781 RVA: 0x000397B4 File Offset: 0x000379B4
	public string external_service_org_scoped_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAccountAssociation_external_service_org_scoped_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAccountAssociation_external_service_org_scoped_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x060012B0 RID: 4784 RVA: 0x00039804 File Offset: 0x00037A04
	// (set) Token: 0x060012AF RID: 4783 RVA: 0x000397E9 File Offset: 0x000379E9
	public string external_service_user_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAccountAssociation_external_service_user_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAccountAssociation_external_service_user_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002A8 RID: 680
	// (get) Token: 0x060012B2 RID: 4786 RVA: 0x00039839 File Offset: 0x00037A39
	// (set) Token: 0x060012B1 RID: 4785 RVA: 0x0003981E File Offset: 0x00037A1E
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAccountAssociation_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAccountAssociation_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002A9 RID: 681
	// (get) Token: 0x060012B4 RID: 4788 RVA: 0x0003986E File Offset: 0x00037A6E
	// (set) Token: 0x060012B3 RID: 4787 RVA: 0x00039853 File Offset: 0x00037A53
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAccountAssociation_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAccountAssociation_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002AA RID: 682
	// (get) Token: 0x060012B6 RID: 4790 RVA: 0x000398A3 File Offset: 0x00037AA3
	// (set) Token: 0x060012B5 RID: 4789 RVA: 0x00039888 File Offset: 0x00037A88
	public string created_time
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAccountAssociation_created_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAccountAssociation_created_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060012B7 RID: 4791 RVA: 0x000398BD File Offset: 0x00037ABD
	public bool ParseFromJson(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t object_)
	{
		bool result = MothershipApiPINVOKE.MothershipAccountAssociation_ParseFromJson(this.swigCPtr, SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t.getCPtr(object_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060012B8 RID: 4792 RVA: 0x000398DD File Offset: 0x00037ADD
	public MothershipAccountAssociation() : this(MothershipApiPINVOKE.new_MothershipAccountAssociation(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400037A RID: 890
	private HandleRef swigCPtr;

	// Token: 0x0400037B RID: 891
	protected bool swigCMemOwn;

	// Token: 0x0400037C RID: 892
	public static readonly string mothership_player_id_name = MothershipApiPINVOKE.MothershipAccountAssociation_mothership_player_id_name_get();

	// Token: 0x0400037D RID: 893
	public static readonly string association_id_name = MothershipApiPINVOKE.MothershipAccountAssociation_association_id_name_get();

	// Token: 0x0400037E RID: 894
	public static readonly string external_service_name_name = MothershipApiPINVOKE.MothershipAccountAssociation_external_service_name_name_get();

	// Token: 0x0400037F RID: 895
	public static readonly string external_service_user_id_name = MothershipApiPINVOKE.MothershipAccountAssociation_external_service_user_id_name_get();

	// Token: 0x04000380 RID: 896
	public static readonly string external_service_org_scoped_id_name = MothershipApiPINVOKE.MothershipAccountAssociation_external_service_org_scoped_id_name_get();

	// Token: 0x04000381 RID: 897
	public static readonly string external_service_user_name_name = MothershipApiPINVOKE.MothershipAccountAssociation_external_service_user_name_name_get();

	// Token: 0x04000382 RID: 898
	public static readonly string title_id_name = MothershipApiPINVOKE.MothershipAccountAssociation_title_id_name_get();

	// Token: 0x04000383 RID: 899
	public static readonly string env_id_name = MothershipApiPINVOKE.MothershipAccountAssociation_env_id_name_get();

	// Token: 0x04000384 RID: 900
	public static readonly string created_time_name = MothershipApiPINVOKE.MothershipAccountAssociation_created_time_name_get();
}
