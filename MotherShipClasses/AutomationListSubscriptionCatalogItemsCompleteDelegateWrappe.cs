using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200001A RID: 26
public class AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060001C2 RID: 450 RVA: 0x00006A64 File Offset: 0x00004C64
	internal AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x00006A80 File Offset: 0x00004C80
	internal static HandleRef getCPtr(AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x00006A97 File Offset: 0x00004C97
	internal static HandleRef swigRelease(AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper obj)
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

	// Token: 0x060001C5 RID: 453 RVA: 0x00006AD0 File Offset: 0x00004CD0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x00006B50 File Offset: 0x00004D50
	public AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x00006B71 File Offset: 0x00004D71
	private void SwigDirectorConnect()
	{
		AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper.SwigDelegateAutomationListSubscriptionCatalogItemsCompleteDelegateWrapper_0(AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x00006BB0 File Offset: 0x00004DB0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x00006C7D File Offset: 0x00004E7D
	[MonoPInvokeCallback(typeof(AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper.SwigDelegateAutomationListSubscriptionCatalogItemsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000041 RID: 65
	private HandleRef swigCPtr;

	// Token: 0x04000042 RID: 66
	protected static AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper selfInstance;

	// Token: 0x04000043 RID: 67
	private AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper.SwigDelegateAutomationListSubscriptionCatalogItemsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000044 RID: 68
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000302 RID: 770
	// (Invoke) Token: 0x06004506 RID: 17670
	public delegate void SwigDelegateAutomationListSubscriptionCatalogItemsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
