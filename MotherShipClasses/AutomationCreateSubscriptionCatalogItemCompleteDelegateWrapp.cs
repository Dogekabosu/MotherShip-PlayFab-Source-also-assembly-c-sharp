using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000014 RID: 20
public class AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000182 RID: 386 RVA: 0x00005DF0 File Offset: 0x00003FF0
	internal AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000183 RID: 387 RVA: 0x00005E0C File Offset: 0x0000400C
	internal static HandleRef getCPtr(AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000184 RID: 388 RVA: 0x00005E23 File Offset: 0x00004023
	internal static HandleRef swigRelease(AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper obj)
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

	// Token: 0x06000185 RID: 389 RVA: 0x00005E5C File Offset: 0x0000405C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000186 RID: 390 RVA: 0x00005EDC File Offset: 0x000040DC
	public AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000187 RID: 391 RVA: 0x00005EFD File Offset: 0x000040FD
	private void SwigDirectorConnect()
	{
		AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper.SwigDelegateAutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper_0(AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000188 RID: 392 RVA: 0x00005F3C File Offset: 0x0000413C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000189 RID: 393 RVA: 0x00006009 File Offset: 0x00004209
	[MonoPInvokeCallback(typeof(AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper.SwigDelegateAutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000035 RID: 53
	private HandleRef swigCPtr;

	// Token: 0x04000036 RID: 54
	protected static AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper selfInstance;

	// Token: 0x04000037 RID: 55
	private AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper.SwigDelegateAutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000038 RID: 56
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000300 RID: 768
	// (Invoke) Token: 0x060044FE RID: 17662
	public delegate void SwigDelegateAutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
