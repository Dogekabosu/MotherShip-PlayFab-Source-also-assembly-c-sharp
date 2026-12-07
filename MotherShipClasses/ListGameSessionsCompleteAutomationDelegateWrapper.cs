using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000137 RID: 311
public class ListGameSessionsCompleteAutomationDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000EE6 RID: 3814 RVA: 0x0002E580 File Offset: 0x0002C780
	internal ListGameSessionsCompleteAutomationDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListGameSessionsCompleteAutomationDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000EE7 RID: 3815 RVA: 0x0002E59C File Offset: 0x0002C79C
	internal static HandleRef getCPtr(ListGameSessionsCompleteAutomationDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000EE8 RID: 3816 RVA: 0x0002E5B3 File Offset: 0x0002C7B3
	internal static HandleRef swigRelease(ListGameSessionsCompleteAutomationDelegateWrapper obj)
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

	// Token: 0x06000EE9 RID: 3817 RVA: 0x0002E5EC File Offset: 0x0002C7EC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListGameSessionsCompleteAutomationDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000EEA RID: 3818 RVA: 0x0002E66C File Offset: 0x0002C86C
	public ListGameSessionsCompleteAutomationDelegateWrapper() : this(MothershipApiPINVOKE.new_ListGameSessionsCompleteAutomationDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000EEB RID: 3819 RVA: 0x0002E68D File Offset: 0x0002C88D
	private void SwigDirectorConnect()
	{
		ListGameSessionsCompleteAutomationDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListGameSessionsCompleteAutomationDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListGameSessionsCompleteAutomationDelegateWrapper.SwigDelegateListGameSessionsCompleteAutomationDelegateWrapper_0(ListGameSessionsCompleteAutomationDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListGameSessionsCompleteAutomationDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000EEC RID: 3820 RVA: 0x0002E6CC File Offset: 0x0002C8CC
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListGameSessionsCompleteAutomationDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000EED RID: 3821 RVA: 0x0002E799 File Offset: 0x0002C999
	[MonoPInvokeCallback(typeof(ListGameSessionsCompleteAutomationDelegateWrapper.SwigDelegateListGameSessionsCompleteAutomationDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListGameSessionsCompleteAutomationDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040002CD RID: 717
	private HandleRef swigCPtr;

	// Token: 0x040002CE RID: 718
	protected static ListGameSessionsCompleteAutomationDelegateWrapper selfInstance;

	// Token: 0x040002CF RID: 719
	private ListGameSessionsCompleteAutomationDelegateWrapper.SwigDelegateListGameSessionsCompleteAutomationDelegateWrapper_0 swigDelegate0;

	// Token: 0x040002D0 RID: 720
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200036B RID: 875
	// (Invoke) Token: 0x060046BE RID: 18110
	public delegate void SwigDelegateListGameSessionsCompleteAutomationDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
