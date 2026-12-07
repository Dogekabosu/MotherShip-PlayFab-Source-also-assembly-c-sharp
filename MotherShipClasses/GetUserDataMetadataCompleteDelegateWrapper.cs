using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000FC RID: 252
public class GetUserDataMetadataCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000B3B RID: 2875 RVA: 0x000245C7 File Offset: 0x000227C7
	internal GetUserDataMetadataCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetUserDataMetadataCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000B3C RID: 2876 RVA: 0x000245E3 File Offset: 0x000227E3
	internal static HandleRef getCPtr(GetUserDataMetadataCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000B3D RID: 2877 RVA: 0x000245FA File Offset: 0x000227FA
	internal static HandleRef swigRelease(GetUserDataMetadataCompleteDelegateWrapper obj)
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

	// Token: 0x06000B3E RID: 2878 RVA: 0x00024634 File Offset: 0x00022834
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetUserDataMetadataCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000B3F RID: 2879 RVA: 0x000246B4 File Offset: 0x000228B4
	public GetUserDataMetadataCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_GetUserDataMetadataCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000B40 RID: 2880 RVA: 0x000246D5 File Offset: 0x000228D5
	private void SwigDirectorConnect()
	{
		GetUserDataMetadataCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetUserDataMetadataCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetUserDataMetadataCompleteDelegateWrapper.SwigDelegateGetUserDataMetadataCompleteDelegateWrapper_0(GetUserDataMetadataCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetUserDataMetadataCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000B41 RID: 2881 RVA: 0x00024714 File Offset: 0x00022914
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetUserDataMetadataCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000B42 RID: 2882 RVA: 0x000247E1 File Offset: 0x000229E1
	[MonoPInvokeCallback(typeof(GetUserDataMetadataCompleteDelegateWrapper.SwigDelegateGetUserDataMetadataCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetUserDataMetadataCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000257 RID: 599
	private HandleRef swigCPtr;

	// Token: 0x04000258 RID: 600
	protected static GetUserDataMetadataCompleteDelegateWrapper selfInstance;

	// Token: 0x04000259 RID: 601
	private GetUserDataMetadataCompleteDelegateWrapper.SwigDelegateGetUserDataMetadataCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400025A RID: 602
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000356 RID: 854
	// (Invoke) Token: 0x0600465A RID: 18010
	public delegate void SwigDelegateGetUserDataMetadataCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
