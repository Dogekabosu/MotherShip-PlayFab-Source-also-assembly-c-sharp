using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000017 RID: 23
public class AutomationGetPlayerSubscriptionCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060001A4 RID: 420 RVA: 0x00006460 File Offset: 0x00004660
	internal AutomationGetPlayerSubscriptionCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AutomationGetPlayerSubscriptionCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x0000647C File Offset: 0x0000467C
	internal static HandleRef getCPtr(AutomationGetPlayerSubscriptionCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x00006493 File Offset: 0x00004693
	internal static HandleRef swigRelease(AutomationGetPlayerSubscriptionCompleteDelegateWrapper obj)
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

	// Token: 0x060001A7 RID: 423 RVA: 0x000064CC File Offset: 0x000046CC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AutomationGetPlayerSubscriptionCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x0000654C File Offset: 0x0000474C
	public AutomationGetPlayerSubscriptionCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_AutomationGetPlayerSubscriptionCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x0000656D File Offset: 0x0000476D
	private void SwigDirectorConnect()
	{
		AutomationGetPlayerSubscriptionCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", AutomationGetPlayerSubscriptionCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new AutomationGetPlayerSubscriptionCompleteDelegateWrapper.SwigDelegateAutomationGetPlayerSubscriptionCompleteDelegateWrapper_0(AutomationGetPlayerSubscriptionCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.AutomationGetPlayerSubscriptionCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060001AA RID: 426 RVA: 0x000065AC File Offset: 0x000047AC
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(AutomationGetPlayerSubscriptionCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060001AB RID: 427 RVA: 0x00006679 File Offset: 0x00004879
	[MonoPInvokeCallback(typeof(AutomationGetPlayerSubscriptionCompleteDelegateWrapper.SwigDelegateAutomationGetPlayerSubscriptionCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		AutomationGetPlayerSubscriptionCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400003B RID: 59
	private HandleRef swigCPtr;

	// Token: 0x0400003C RID: 60
	protected static AutomationGetPlayerSubscriptionCompleteDelegateWrapper selfInstance;

	// Token: 0x0400003D RID: 61
	private AutomationGetPlayerSubscriptionCompleteDelegateWrapper.SwigDelegateAutomationGetPlayerSubscriptionCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400003E RID: 62
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000301 RID: 769
	// (Invoke) Token: 0x06004502 RID: 17666
	public delegate void SwigDelegateAutomationGetPlayerSubscriptionCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
