using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200013E RID: 318
public class ListMothershipTitleDataCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000F2E RID: 3886 RVA: 0x0002F530 File Offset: 0x0002D730
	internal ListMothershipTitleDataCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListMothershipTitleDataCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F2F RID: 3887 RVA: 0x0002F54C File Offset: 0x0002D74C
	internal static HandleRef getCPtr(ListMothershipTitleDataCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F30 RID: 3888 RVA: 0x0002F563 File Offset: 0x0002D763
	internal static HandleRef swigRelease(ListMothershipTitleDataCompleteDelegateWrapper obj)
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

	// Token: 0x06000F31 RID: 3889 RVA: 0x0002F59C File Offset: 0x0002D79C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListMothershipTitleDataCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000F32 RID: 3890 RVA: 0x0002F61C File Offset: 0x0002D81C
	public ListMothershipTitleDataCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListMothershipTitleDataCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000F33 RID: 3891 RVA: 0x0002F63D File Offset: 0x0002D83D
	private void SwigDirectorConnect()
	{
		ListMothershipTitleDataCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListMothershipTitleDataCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListMothershipTitleDataCompleteDelegateWrapper.SwigDelegateListMothershipTitleDataCompleteDelegateWrapper_0(ListMothershipTitleDataCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListMothershipTitleDataCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000F34 RID: 3892 RVA: 0x0002F67C File Offset: 0x0002D87C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListMothershipTitleDataCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000F35 RID: 3893 RVA: 0x0002F749 File Offset: 0x0002D949
	[MonoPInvokeCallback(typeof(ListMothershipTitleDataCompleteDelegateWrapper.SwigDelegateListMothershipTitleDataCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListMothershipTitleDataCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040002E0 RID: 736
	private HandleRef swigCPtr;

	// Token: 0x040002E1 RID: 737
	protected static ListMothershipTitleDataCompleteDelegateWrapper selfInstance;

	// Token: 0x040002E2 RID: 738
	private ListMothershipTitleDataCompleteDelegateWrapper.SwigDelegateListMothershipTitleDataCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040002E3 RID: 739
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200036F RID: 879
	// (Invoke) Token: 0x060046CE RID: 18126
	public delegate void SwigDelegateListMothershipTitleDataCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
