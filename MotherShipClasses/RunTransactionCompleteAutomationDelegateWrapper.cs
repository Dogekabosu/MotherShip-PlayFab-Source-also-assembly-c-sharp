using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000210 RID: 528
public class RunTransactionCompleteAutomationDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003965 RID: 14693 RVA: 0x0005538F File Offset: 0x0005358F
	internal RunTransactionCompleteAutomationDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RunTransactionCompleteAutomationDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003966 RID: 14694 RVA: 0x000553AB File Offset: 0x000535AB
	internal static HandleRef getCPtr(RunTransactionCompleteAutomationDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003967 RID: 14695 RVA: 0x000553C2 File Offset: 0x000535C2
	internal static HandleRef swigRelease(RunTransactionCompleteAutomationDelegateWrapper obj)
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

	// Token: 0x06003968 RID: 14696 RVA: 0x000553FC File Offset: 0x000535FC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RunTransactionCompleteAutomationDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003969 RID: 14697 RVA: 0x0005547C File Offset: 0x0005367C
	public RunTransactionCompleteAutomationDelegateWrapper() : this(MothershipApiPINVOKE.new_RunTransactionCompleteAutomationDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600396A RID: 14698 RVA: 0x0005549D File Offset: 0x0005369D
	private void SwigDirectorConnect()
	{
		RunTransactionCompleteAutomationDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", RunTransactionCompleteAutomationDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new RunTransactionCompleteAutomationDelegateWrapper.SwigDelegateRunTransactionCompleteAutomationDelegateWrapper_0(RunTransactionCompleteAutomationDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.RunTransactionCompleteAutomationDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600396B RID: 14699 RVA: 0x000554DC File Offset: 0x000536DC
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(RunTransactionCompleteAutomationDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600396C RID: 14700 RVA: 0x000555A9 File Offset: 0x000537A9
	[MonoPInvokeCallback(typeof(RunTransactionCompleteAutomationDelegateWrapper.SwigDelegateRunTransactionCompleteAutomationDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		RunTransactionCompleteAutomationDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004BE RID: 1214
	private HandleRef swigCPtr;

	// Token: 0x040004BF RID: 1215
	protected static RunTransactionCompleteAutomationDelegateWrapper selfInstance;

	// Token: 0x040004C0 RID: 1216
	private RunTransactionCompleteAutomationDelegateWrapper.SwigDelegateRunTransactionCompleteAutomationDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004C1 RID: 1217
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003B4 RID: 948
	// (Invoke) Token: 0x06004831 RID: 18481
	public delegate void SwigDelegateRunTransactionCompleteAutomationDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
