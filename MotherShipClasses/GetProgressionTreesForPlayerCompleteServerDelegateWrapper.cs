using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000E1 RID: 225
public class GetProgressionTreesForPlayerCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000A3B RID: 2619 RVA: 0x0002101C File Offset: 0x0001F21C
	internal GetProgressionTreesForPlayerCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetProgressionTreesForPlayerCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000A3C RID: 2620 RVA: 0x00021038 File Offset: 0x0001F238
	internal static HandleRef getCPtr(GetProgressionTreesForPlayerCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000A3D RID: 2621 RVA: 0x0002104F File Offset: 0x0001F24F
	internal static HandleRef swigRelease(GetProgressionTreesForPlayerCompleteServerDelegateWrapper obj)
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

	// Token: 0x06000A3E RID: 2622 RVA: 0x00021088 File Offset: 0x0001F288
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetProgressionTreesForPlayerCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000A3F RID: 2623 RVA: 0x00021108 File Offset: 0x0001F308
	public GetProgressionTreesForPlayerCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_GetProgressionTreesForPlayerCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000A40 RID: 2624 RVA: 0x00021129 File Offset: 0x0001F329
	private void SwigDirectorConnect()
	{
		GetProgressionTreesForPlayerCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetProgressionTreesForPlayerCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetProgressionTreesForPlayerCompleteServerDelegateWrapper.SwigDelegateGetProgressionTreesForPlayerCompleteServerDelegateWrapper_0(GetProgressionTreesForPlayerCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetProgressionTreesForPlayerCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000A41 RID: 2625 RVA: 0x00021168 File Offset: 0x0001F368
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetProgressionTreesForPlayerCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000A42 RID: 2626 RVA: 0x00021235 File Offset: 0x0001F435
	[MonoPInvokeCallback(typeof(GetProgressionTreesForPlayerCompleteServerDelegateWrapper.SwigDelegateGetProgressionTreesForPlayerCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetProgressionTreesForPlayerCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400021B RID: 539
	private HandleRef swigCPtr;

	// Token: 0x0400021C RID: 540
	protected static GetProgressionTreesForPlayerCompleteServerDelegateWrapper selfInstance;

	// Token: 0x0400021D RID: 541
	private GetProgressionTreesForPlayerCompleteServerDelegateWrapper.SwigDelegateGetProgressionTreesForPlayerCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400021E RID: 542
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200034C RID: 844
	// (Invoke) Token: 0x06004632 RID: 17970
	public delegate void SwigDelegateGetProgressionTreesForPlayerCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
