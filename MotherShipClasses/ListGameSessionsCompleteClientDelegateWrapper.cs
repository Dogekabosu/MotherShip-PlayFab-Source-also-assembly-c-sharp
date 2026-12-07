using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000138 RID: 312
public class ListGameSessionsCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000EEF RID: 3823 RVA: 0x0002E804 File Offset: 0x0002CA04
	internal ListGameSessionsCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListGameSessionsCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000EF0 RID: 3824 RVA: 0x0002E820 File Offset: 0x0002CA20
	internal static HandleRef getCPtr(ListGameSessionsCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000EF1 RID: 3825 RVA: 0x0002E837 File Offset: 0x0002CA37
	internal static HandleRef swigRelease(ListGameSessionsCompleteClientDelegateWrapper obj)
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

	// Token: 0x06000EF2 RID: 3826 RVA: 0x0002E870 File Offset: 0x0002CA70
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListGameSessionsCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000EF3 RID: 3827 RVA: 0x0002E8F0 File Offset: 0x0002CAF0
	public ListGameSessionsCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_ListGameSessionsCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000EF4 RID: 3828 RVA: 0x0002E911 File Offset: 0x0002CB11
	private void SwigDirectorConnect()
	{
		ListGameSessionsCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListGameSessionsCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListGameSessionsCompleteClientDelegateWrapper.SwigDelegateListGameSessionsCompleteClientDelegateWrapper_0(ListGameSessionsCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListGameSessionsCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000EF5 RID: 3829 RVA: 0x0002E950 File Offset: 0x0002CB50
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListGameSessionsCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000EF6 RID: 3830 RVA: 0x0002EA1D File Offset: 0x0002CC1D
	[MonoPInvokeCallback(typeof(ListGameSessionsCompleteClientDelegateWrapper.SwigDelegateListGameSessionsCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListGameSessionsCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040002D1 RID: 721
	private HandleRef swigCPtr;

	// Token: 0x040002D2 RID: 722
	protected static ListGameSessionsCompleteClientDelegateWrapper selfInstance;

	// Token: 0x040002D3 RID: 723
	private ListGameSessionsCompleteClientDelegateWrapper.SwigDelegateListGameSessionsCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x040002D4 RID: 724
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200036C RID: 876
	// (Invoke) Token: 0x060046C2 RID: 18114
	public delegate void SwigDelegateListGameSessionsCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
