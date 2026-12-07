using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000162 RID: 354
public class ListUserDataCompleteAutomationDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060010DC RID: 4316 RVA: 0x0003479F File Offset: 0x0003299F
	internal ListUserDataCompleteAutomationDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListUserDataCompleteAutomationDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060010DD RID: 4317 RVA: 0x000347BB File Offset: 0x000329BB
	internal static HandleRef getCPtr(ListUserDataCompleteAutomationDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x000347D2 File Offset: 0x000329D2
	internal static HandleRef swigRelease(ListUserDataCompleteAutomationDelegateWrapper obj)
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

	// Token: 0x060010DF RID: 4319 RVA: 0x0003480C File Offset: 0x00032A0C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListUserDataCompleteAutomationDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060010E0 RID: 4320 RVA: 0x0003488C File Offset: 0x00032A8C
	public ListUserDataCompleteAutomationDelegateWrapper() : this(MothershipApiPINVOKE.new_ListUserDataCompleteAutomationDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060010E1 RID: 4321 RVA: 0x000348AD File Offset: 0x00032AAD
	private void SwigDirectorConnect()
	{
		ListUserDataCompleteAutomationDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListUserDataCompleteAutomationDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListUserDataCompleteAutomationDelegateWrapper.SwigDelegateListUserDataCompleteAutomationDelegateWrapper_0(ListUserDataCompleteAutomationDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListUserDataCompleteAutomationDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060010E2 RID: 4322 RVA: 0x000348EC File Offset: 0x00032AEC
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListUserDataCompleteAutomationDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060010E3 RID: 4323 RVA: 0x000349B9 File Offset: 0x00032BB9
	[MonoPInvokeCallback(typeof(ListUserDataCompleteAutomationDelegateWrapper.SwigDelegateListUserDataCompleteAutomationDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListUserDataCompleteAutomationDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400032F RID: 815
	private HandleRef swigCPtr;

	// Token: 0x04000330 RID: 816
	protected static ListUserDataCompleteAutomationDelegateWrapper selfInstance;

	// Token: 0x04000331 RID: 817
	private ListUserDataCompleteAutomationDelegateWrapper.SwigDelegateListUserDataCompleteAutomationDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000332 RID: 818
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200037D RID: 893
	// (Invoke) Token: 0x0600470A RID: 18186
	public delegate void SwigDelegateListUserDataCompleteAutomationDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
