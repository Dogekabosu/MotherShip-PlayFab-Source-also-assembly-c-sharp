using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000139 RID: 313
public class ListGameSessionsCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000EF8 RID: 3832 RVA: 0x0002EA88 File Offset: 0x0002CC88
	internal ListGameSessionsCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListGameSessionsCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000EF9 RID: 3833 RVA: 0x0002EAA4 File Offset: 0x0002CCA4
	internal static HandleRef getCPtr(ListGameSessionsCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000EFA RID: 3834 RVA: 0x0002EABB File Offset: 0x0002CCBB
	internal static HandleRef swigRelease(ListGameSessionsCompleteServerDelegateWrapper obj)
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

	// Token: 0x06000EFB RID: 3835 RVA: 0x0002EAF4 File Offset: 0x0002CCF4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListGameSessionsCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000EFC RID: 3836 RVA: 0x0002EB74 File Offset: 0x0002CD74
	public ListGameSessionsCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_ListGameSessionsCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000EFD RID: 3837 RVA: 0x0002EB95 File Offset: 0x0002CD95
	private void SwigDirectorConnect()
	{
		ListGameSessionsCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListGameSessionsCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListGameSessionsCompleteServerDelegateWrapper.SwigDelegateListGameSessionsCompleteServerDelegateWrapper_0(ListGameSessionsCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListGameSessionsCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000EFE RID: 3838 RVA: 0x0002EBD4 File Offset: 0x0002CDD4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListGameSessionsCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000EFF RID: 3839 RVA: 0x0002ECA1 File Offset: 0x0002CEA1
	[MonoPInvokeCallback(typeof(ListGameSessionsCompleteServerDelegateWrapper.SwigDelegateListGameSessionsCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListGameSessionsCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040002D5 RID: 725
	private HandleRef swigCPtr;

	// Token: 0x040002D6 RID: 726
	protected static ListGameSessionsCompleteServerDelegateWrapper selfInstance;

	// Token: 0x040002D7 RID: 727
	private ListGameSessionsCompleteServerDelegateWrapper.SwigDelegateListGameSessionsCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x040002D8 RID: 728
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200036D RID: 877
	// (Invoke) Token: 0x060046C6 RID: 18118
	public delegate void SwigDelegateListGameSessionsCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
