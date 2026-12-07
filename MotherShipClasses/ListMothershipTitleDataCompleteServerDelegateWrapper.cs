using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200013F RID: 319
public class ListMothershipTitleDataCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000F37 RID: 3895 RVA: 0x0002F7B4 File Offset: 0x0002D9B4
	internal ListMothershipTitleDataCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListMothershipTitleDataCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F38 RID: 3896 RVA: 0x0002F7D0 File Offset: 0x0002D9D0
	internal static HandleRef getCPtr(ListMothershipTitleDataCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F39 RID: 3897 RVA: 0x0002F7E7 File Offset: 0x0002D9E7
	internal static HandleRef swigRelease(ListMothershipTitleDataCompleteServerDelegateWrapper obj)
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

	// Token: 0x06000F3A RID: 3898 RVA: 0x0002F820 File Offset: 0x0002DA20
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListMothershipTitleDataCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000F3B RID: 3899 RVA: 0x0002F8A0 File Offset: 0x0002DAA0
	public ListMothershipTitleDataCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_ListMothershipTitleDataCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000F3C RID: 3900 RVA: 0x0002F8C1 File Offset: 0x0002DAC1
	private void SwigDirectorConnect()
	{
		ListMothershipTitleDataCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListMothershipTitleDataCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListMothershipTitleDataCompleteServerDelegateWrapper.SwigDelegateListMothershipTitleDataCompleteServerDelegateWrapper_0(ListMothershipTitleDataCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListMothershipTitleDataCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000F3D RID: 3901 RVA: 0x0002F900 File Offset: 0x0002DB00
	private bool SwigDerivedClassHasMethod(string methodName, Type[] methodTypes)
	{
		foreach (MethodInfo methodInfo in base.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
		{
			if (!(methodInfo.DeclaringType == null) && !(methodInfo.Name != methodName))
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters.Length == methodTypes.Length)
				{
					bool flag = true;
					for (int j = 0; j < parameters.Length; j++)
					{
						if (parameters[j].ParameterType != methodTypes[j])
						{
							flag = false;
							break;
						}
					}
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListMothershipTitleDataCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000F3E RID: 3902 RVA: 0x0002F9CD File Offset: 0x0002DBCD
	[MonoPInvokeCallback(typeof(ListMothershipTitleDataCompleteServerDelegateWrapper.SwigDelegateListMothershipTitleDataCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListMothershipTitleDataCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040002E4 RID: 740
	private HandleRef swigCPtr;

	// Token: 0x040002E5 RID: 741
	protected static ListMothershipTitleDataCompleteServerDelegateWrapper selfInstance;

	// Token: 0x040002E6 RID: 742
	private ListMothershipTitleDataCompleteServerDelegateWrapper.SwigDelegateListMothershipTitleDataCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x040002E7 RID: 743
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000370 RID: 880
	// (Invoke) Token: 0x060046D2 RID: 18130
	public delegate void SwigDelegateListMothershipTitleDataCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
