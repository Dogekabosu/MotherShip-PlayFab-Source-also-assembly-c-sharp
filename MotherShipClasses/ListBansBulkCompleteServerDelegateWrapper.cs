using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200011E RID: 286
public class ListBansBulkCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000D68 RID: 3432 RVA: 0x0002A43C File Offset: 0x0002863C
	internal ListBansBulkCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListBansBulkCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000D69 RID: 3433 RVA: 0x0002A458 File Offset: 0x00028658
	internal static HandleRef getCPtr(ListBansBulkCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000D6A RID: 3434 RVA: 0x0002A46F File Offset: 0x0002866F
	internal static HandleRef swigRelease(ListBansBulkCompleteServerDelegateWrapper obj)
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

	// Token: 0x06000D6B RID: 3435 RVA: 0x0002A4A8 File Offset: 0x000286A8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListBansBulkCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000D6C RID: 3436 RVA: 0x0002A528 File Offset: 0x00028728
	public ListBansBulkCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_ListBansBulkCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000D6D RID: 3437 RVA: 0x0002A549 File Offset: 0x00028749
	private void SwigDirectorConnect()
	{
		ListBansBulkCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListBansBulkCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListBansBulkCompleteServerDelegateWrapper.SwigDelegateListBansBulkCompleteServerDelegateWrapper_0(ListBansBulkCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListBansBulkCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000D6E RID: 3438 RVA: 0x0002A588 File Offset: 0x00028788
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListBansBulkCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000D6F RID: 3439 RVA: 0x0002A655 File Offset: 0x00028855
	[MonoPInvokeCallback(typeof(ListBansBulkCompleteServerDelegateWrapper.SwigDelegateListBansBulkCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListBansBulkCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040002A2 RID: 674
	private HandleRef swigCPtr;

	// Token: 0x040002A3 RID: 675
	protected static ListBansBulkCompleteServerDelegateWrapper selfInstance;

	// Token: 0x040002A4 RID: 676
	private ListBansBulkCompleteServerDelegateWrapper.SwigDelegateListBansBulkCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x040002A5 RID: 677
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000363 RID: 867
	// (Invoke) Token: 0x06004698 RID: 18072
	public delegate void SwigDelegateListBansBulkCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
