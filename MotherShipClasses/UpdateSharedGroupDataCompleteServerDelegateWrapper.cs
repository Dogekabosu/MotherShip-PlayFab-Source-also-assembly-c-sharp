using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020002AA RID: 682
public class UpdateSharedGroupDataCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600417B RID: 16763 RVA: 0x0006B9B4 File Offset: 0x00069BB4
	internal UpdateSharedGroupDataCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateSharedGroupDataCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600417C RID: 16764 RVA: 0x0006B9D0 File Offset: 0x00069BD0
	internal static HandleRef getCPtr(UpdateSharedGroupDataCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600417D RID: 16765 RVA: 0x0006B9E7 File Offset: 0x00069BE7
	internal static HandleRef swigRelease(UpdateSharedGroupDataCompleteServerDelegateWrapper obj)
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

	// Token: 0x0600417E RID: 16766 RVA: 0x0006BA20 File Offset: 0x00069C20
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateSharedGroupDataCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600417F RID: 16767 RVA: 0x0006BAA0 File Offset: 0x00069CA0
	public UpdateSharedGroupDataCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateSharedGroupDataCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06004180 RID: 16768 RVA: 0x0006BAC1 File Offset: 0x00069CC1
	private void SwigDirectorConnect()
	{
		UpdateSharedGroupDataCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateSharedGroupDataCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateSharedGroupDataCompleteServerDelegateWrapper.SwigDelegateUpdateSharedGroupDataCompleteServerDelegateWrapper_0(UpdateSharedGroupDataCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateSharedGroupDataCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06004181 RID: 16769 RVA: 0x0006BB00 File Offset: 0x00069D00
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateSharedGroupDataCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06004182 RID: 16770 RVA: 0x0006BBCD File Offset: 0x00069DCD
	[MonoPInvokeCallback(typeof(UpdateSharedGroupDataCompleteServerDelegateWrapper.SwigDelegateUpdateSharedGroupDataCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateSharedGroupDataCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005E4 RID: 1508
	private HandleRef swigCPtr;

	// Token: 0x040005E5 RID: 1509
	protected static UpdateSharedGroupDataCompleteServerDelegateWrapper selfInstance;

	// Token: 0x040005E6 RID: 1510
	private UpdateSharedGroupDataCompleteServerDelegateWrapper.SwigDelegateUpdateSharedGroupDataCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005E7 RID: 1511
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003E9 RID: 1001
	// (Invoke) Token: 0x06004921 RID: 18721
	public delegate void SwigDelegateUpdateSharedGroupDataCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
