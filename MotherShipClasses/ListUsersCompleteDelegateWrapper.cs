using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200016A RID: 362
public class ListUsersCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06001128 RID: 4392 RVA: 0x00035884 File Offset: 0x00033A84
	internal ListUsersCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListUsersCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001129 RID: 4393 RVA: 0x000358A0 File Offset: 0x00033AA0
	internal static HandleRef getCPtr(ListUsersCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600112A RID: 4394 RVA: 0x000358B7 File Offset: 0x00033AB7
	internal static HandleRef swigRelease(ListUsersCompleteDelegateWrapper obj)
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

	// Token: 0x0600112B RID: 4395 RVA: 0x000358F0 File Offset: 0x00033AF0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListUsersCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600112C RID: 4396 RVA: 0x00035970 File Offset: 0x00033B70
	public ListUsersCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListUsersCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600112D RID: 4397 RVA: 0x00035991 File Offset: 0x00033B91
	private void SwigDirectorConnect()
	{
		ListUsersCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListUsersCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListUsersCompleteDelegateWrapper.SwigDelegateListUsersCompleteDelegateWrapper_0(ListUsersCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListUsersCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x000359D0 File Offset: 0x00033BD0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListUsersCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600112F RID: 4399 RVA: 0x00035A9D File Offset: 0x00033C9D
	[MonoPInvokeCallback(typeof(ListUsersCompleteDelegateWrapper.SwigDelegateListUsersCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListUsersCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000343 RID: 835
	private HandleRef swigCPtr;

	// Token: 0x04000344 RID: 836
	protected static ListUsersCompleteDelegateWrapper selfInstance;

	// Token: 0x04000345 RID: 837
	private ListUsersCompleteDelegateWrapper.SwigDelegateListUsersCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000346 RID: 838
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000381 RID: 897
	// (Invoke) Token: 0x0600471A RID: 18202
	public delegate void SwigDelegateListUsersCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
