using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000287 RID: 647
public class UpdateGameSessionCompleteAutomationDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600400D RID: 16397 RVA: 0x00067138 File Offset: 0x00065338
	internal UpdateGameSessionCompleteAutomationDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateGameSessionCompleteAutomationDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600400E RID: 16398 RVA: 0x00067154 File Offset: 0x00065354
	internal static HandleRef getCPtr(UpdateGameSessionCompleteAutomationDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600400F RID: 16399 RVA: 0x0006716B File Offset: 0x0006536B
	internal static HandleRef swigRelease(UpdateGameSessionCompleteAutomationDelegateWrapper obj)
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

	// Token: 0x06004010 RID: 16400 RVA: 0x000671A4 File Offset: 0x000653A4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateGameSessionCompleteAutomationDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004011 RID: 16401 RVA: 0x00067224 File Offset: 0x00065424
	public UpdateGameSessionCompleteAutomationDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateGameSessionCompleteAutomationDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06004012 RID: 16402 RVA: 0x00067245 File Offset: 0x00065445
	private void SwigDirectorConnect()
	{
		UpdateGameSessionCompleteAutomationDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateGameSessionCompleteAutomationDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateGameSessionCompleteAutomationDelegateWrapper.SwigDelegateUpdateGameSessionCompleteAutomationDelegateWrapper_0(UpdateGameSessionCompleteAutomationDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateGameSessionCompleteAutomationDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06004013 RID: 16403 RVA: 0x00067284 File Offset: 0x00065484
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateGameSessionCompleteAutomationDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06004014 RID: 16404 RVA: 0x00067351 File Offset: 0x00065551
	[MonoPInvokeCallback(typeof(UpdateGameSessionCompleteAutomationDelegateWrapper.SwigDelegateUpdateGameSessionCompleteAutomationDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateGameSessionCompleteAutomationDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400059A RID: 1434
	private HandleRef swigCPtr;

	// Token: 0x0400059B RID: 1435
	protected static UpdateGameSessionCompleteAutomationDelegateWrapper selfInstance;

	// Token: 0x0400059C RID: 1436
	private UpdateGameSessionCompleteAutomationDelegateWrapper.SwigDelegateUpdateGameSessionCompleteAutomationDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400059D RID: 1437
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003DC RID: 988
	// (Invoke) Token: 0x060048ED RID: 18669
	public delegate void SwigDelegateUpdateGameSessionCompleteAutomationDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
