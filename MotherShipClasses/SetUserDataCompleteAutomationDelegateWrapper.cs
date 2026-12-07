using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000231 RID: 561
public class SetUserDataCompleteAutomationDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003AB5 RID: 15029 RVA: 0x000596E0 File Offset: 0x000578E0
	internal SetUserDataCompleteAutomationDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SetUserDataCompleteAutomationDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003AB6 RID: 15030 RVA: 0x000596FC File Offset: 0x000578FC
	internal static HandleRef getCPtr(SetUserDataCompleteAutomationDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003AB7 RID: 15031 RVA: 0x00059713 File Offset: 0x00057913
	internal static HandleRef swigRelease(SetUserDataCompleteAutomationDelegateWrapper obj)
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

	// Token: 0x06003AB8 RID: 15032 RVA: 0x0005974C File Offset: 0x0005794C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SetUserDataCompleteAutomationDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003AB9 RID: 15033 RVA: 0x000597CC File Offset: 0x000579CC
	public SetUserDataCompleteAutomationDelegateWrapper(MothershipAutomationApiClient automationApiClient) : this(MothershipApiPINVOKE.new_SetUserDataCompleteAutomationDelegateWrapper__SWIG_0(MothershipAutomationApiClient.getCPtr(automationApiClient)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003ABA RID: 15034 RVA: 0x000597F3 File Offset: 0x000579F3
	public SetUserDataCompleteAutomationDelegateWrapper(SetUserDataCompleteAutomationDelegateWrapper other) : this(MothershipApiPINVOKE.new_SetUserDataCompleteAutomationDelegateWrapper__SWIG_1(SetUserDataCompleteAutomationDelegateWrapper.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003ABB RID: 15035 RVA: 0x0005981A File Offset: 0x00057A1A
	private void SwigDirectorConnect()
	{
		SetUserDataCompleteAutomationDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", SetUserDataCompleteAutomationDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new SetUserDataCompleteAutomationDelegateWrapper.SwigDelegateSetUserDataCompleteAutomationDelegateWrapper_0(SetUserDataCompleteAutomationDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.SetUserDataCompleteAutomationDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003ABC RID: 15036 RVA: 0x00059858 File Offset: 0x00057A58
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(SetUserDataCompleteAutomationDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003ABD RID: 15037 RVA: 0x00059925 File Offset: 0x00057B25
	[MonoPInvokeCallback(typeof(SetUserDataCompleteAutomationDelegateWrapper.SwigDelegateSetUserDataCompleteAutomationDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		SetUserDataCompleteAutomationDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000506 RID: 1286
	private HandleRef swigCPtr;

	// Token: 0x04000507 RID: 1287
	protected static SetUserDataCompleteAutomationDelegateWrapper selfInstance;

	// Token: 0x04000508 RID: 1288
	private SetUserDataCompleteAutomationDelegateWrapper.SwigDelegateSetUserDataCompleteAutomationDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000509 RID: 1289
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003C0 RID: 960
	// (Invoke) Token: 0x06004861 RID: 18529
	public delegate void SwigDelegateSetUserDataCompleteAutomationDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
