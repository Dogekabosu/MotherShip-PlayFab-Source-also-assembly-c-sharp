using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000CD RID: 205
public class GetMergedInventoryCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000972 RID: 2418 RVA: 0x0001E633 File Offset: 0x0001C833
	internal GetMergedInventoryCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetMergedInventoryCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000973 RID: 2419 RVA: 0x0001E64F File Offset: 0x0001C84F
	internal static HandleRef getCPtr(GetMergedInventoryCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000974 RID: 2420 RVA: 0x0001E666 File Offset: 0x0001C866
	internal static HandleRef swigRelease(GetMergedInventoryCompleteClientDelegateWrapper obj)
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

	// Token: 0x06000975 RID: 2421 RVA: 0x0001E6A0 File Offset: 0x0001C8A0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetMergedInventoryCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000976 RID: 2422 RVA: 0x0001E720 File Offset: 0x0001C920
	public GetMergedInventoryCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_GetMergedInventoryCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000977 RID: 2423 RVA: 0x0001E741 File Offset: 0x0001C941
	private void SwigDirectorConnect()
	{
		GetMergedInventoryCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetMergedInventoryCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetMergedInventoryCompleteClientDelegateWrapper.SwigDelegateGetMergedInventoryCompleteClientDelegateWrapper_0(GetMergedInventoryCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetMergedInventoryCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000978 RID: 2424 RVA: 0x0001E780 File Offset: 0x0001C980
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetMergedInventoryCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000979 RID: 2425 RVA: 0x0001E84D File Offset: 0x0001CA4D
	[MonoPInvokeCallback(typeof(GetMergedInventoryCompleteClientDelegateWrapper.SwigDelegateGetMergedInventoryCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetMergedInventoryCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040001E9 RID: 489
	private HandleRef swigCPtr;

	// Token: 0x040001EA RID: 490
	protected static GetMergedInventoryCompleteClientDelegateWrapper selfInstance;

	// Token: 0x040001EB RID: 491
	private GetMergedInventoryCompleteClientDelegateWrapper.SwigDelegateGetMergedInventoryCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x040001EC RID: 492
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000343 RID: 835
	// (Invoke) Token: 0x0600460E RID: 17934
	public delegate void SwigDelegateGetMergedInventoryCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
