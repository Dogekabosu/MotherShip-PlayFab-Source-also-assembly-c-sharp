using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000103 RID: 259
public class GetUserInventoryCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000B82 RID: 2946 RVA: 0x00025440 File Offset: 0x00023640
	internal GetUserInventoryCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetUserInventoryCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000B83 RID: 2947 RVA: 0x0002545C File Offset: 0x0002365C
	internal static HandleRef getCPtr(GetUserInventoryCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000B84 RID: 2948 RVA: 0x00025473 File Offset: 0x00023673
	internal static HandleRef swigRelease(GetUserInventoryCompleteServerDelegateWrapper obj)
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

	// Token: 0x06000B85 RID: 2949 RVA: 0x000254AC File Offset: 0x000236AC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetUserInventoryCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000B86 RID: 2950 RVA: 0x0002552C File Offset: 0x0002372C
	public GetUserInventoryCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_GetUserInventoryCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000B87 RID: 2951 RVA: 0x0002554D File Offset: 0x0002374D
	private void SwigDirectorConnect()
	{
		GetUserInventoryCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetUserInventoryCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetUserInventoryCompleteServerDelegateWrapper.SwigDelegateGetUserInventoryCompleteServerDelegateWrapper_0(GetUserInventoryCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetUserInventoryCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000B88 RID: 2952 RVA: 0x0002558C File Offset: 0x0002378C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetUserInventoryCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000B89 RID: 2953 RVA: 0x00025659 File Offset: 0x00023859
	[MonoPInvokeCallback(typeof(GetUserInventoryCompleteServerDelegateWrapper.SwigDelegateGetUserInventoryCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetUserInventoryCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000267 RID: 615
	private HandleRef swigCPtr;

	// Token: 0x04000268 RID: 616
	protected static GetUserInventoryCompleteServerDelegateWrapper selfInstance;

	// Token: 0x04000269 RID: 617
	private GetUserInventoryCompleteServerDelegateWrapper.SwigDelegateGetUserInventoryCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400026A RID: 618
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000359 RID: 857
	// (Invoke) Token: 0x06004666 RID: 18022
	public delegate void SwigDelegateGetUserInventoryCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
