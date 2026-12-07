using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200013D RID: 317
public class ListMothershipTitleDataCompleteAutomationDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000F25 RID: 3877 RVA: 0x0002F2AC File Offset: 0x0002D4AC
	internal ListMothershipTitleDataCompleteAutomationDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListMothershipTitleDataCompleteAutomationDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F26 RID: 3878 RVA: 0x0002F2C8 File Offset: 0x0002D4C8
	internal static HandleRef getCPtr(ListMothershipTitleDataCompleteAutomationDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F27 RID: 3879 RVA: 0x0002F2DF File Offset: 0x0002D4DF
	internal static HandleRef swigRelease(ListMothershipTitleDataCompleteAutomationDelegateWrapper obj)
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

	// Token: 0x06000F28 RID: 3880 RVA: 0x0002F318 File Offset: 0x0002D518
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListMothershipTitleDataCompleteAutomationDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000F29 RID: 3881 RVA: 0x0002F398 File Offset: 0x0002D598
	public ListMothershipTitleDataCompleteAutomationDelegateWrapper() : this(MothershipApiPINVOKE.new_ListMothershipTitleDataCompleteAutomationDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000F2A RID: 3882 RVA: 0x0002F3B9 File Offset: 0x0002D5B9
	private void SwigDirectorConnect()
	{
		ListMothershipTitleDataCompleteAutomationDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListMothershipTitleDataCompleteAutomationDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListMothershipTitleDataCompleteAutomationDelegateWrapper.SwigDelegateListMothershipTitleDataCompleteAutomationDelegateWrapper_0(ListMothershipTitleDataCompleteAutomationDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListMothershipTitleDataCompleteAutomationDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000F2B RID: 3883 RVA: 0x0002F3F8 File Offset: 0x0002D5F8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListMothershipTitleDataCompleteAutomationDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000F2C RID: 3884 RVA: 0x0002F4C5 File Offset: 0x0002D6C5
	[MonoPInvokeCallback(typeof(ListMothershipTitleDataCompleteAutomationDelegateWrapper.SwigDelegateListMothershipTitleDataCompleteAutomationDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListMothershipTitleDataCompleteAutomationDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040002DC RID: 732
	private HandleRef swigCPtr;

	// Token: 0x040002DD RID: 733
	protected static ListMothershipTitleDataCompleteAutomationDelegateWrapper selfInstance;

	// Token: 0x040002DE RID: 734
	private ListMothershipTitleDataCompleteAutomationDelegateWrapper.SwigDelegateListMothershipTitleDataCompleteAutomationDelegateWrapper_0 swigDelegate0;

	// Token: 0x040002DF RID: 735
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200036E RID: 878
	// (Invoke) Token: 0x060046CA RID: 18122
	public delegate void SwigDelegateListMothershipTitleDataCompleteAutomationDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
