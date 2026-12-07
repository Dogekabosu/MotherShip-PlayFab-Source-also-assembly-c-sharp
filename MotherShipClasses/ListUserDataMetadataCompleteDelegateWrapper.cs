using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000165 RID: 357
public class ListUserDataMetadataCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060010F7 RID: 4343 RVA: 0x00034F2C File Offset: 0x0003312C
	internal ListUserDataMetadataCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListUserDataMetadataCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060010F8 RID: 4344 RVA: 0x00034F48 File Offset: 0x00033148
	internal static HandleRef getCPtr(ListUserDataMetadataCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060010F9 RID: 4345 RVA: 0x00034F5F File Offset: 0x0003315F
	internal static HandleRef swigRelease(ListUserDataMetadataCompleteDelegateWrapper obj)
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

	// Token: 0x060010FA RID: 4346 RVA: 0x00034F98 File Offset: 0x00033198
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListUserDataMetadataCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060010FB RID: 4347 RVA: 0x00035018 File Offset: 0x00033218
	public ListUserDataMetadataCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListUserDataMetadataCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060010FC RID: 4348 RVA: 0x00035039 File Offset: 0x00033239
	private void SwigDirectorConnect()
	{
		ListUserDataMetadataCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListUserDataMetadataCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListUserDataMetadataCompleteDelegateWrapper.SwigDelegateListUserDataMetadataCompleteDelegateWrapper_0(ListUserDataMetadataCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListUserDataMetadataCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060010FD RID: 4349 RVA: 0x00035078 File Offset: 0x00033278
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListUserDataMetadataCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060010FE RID: 4350 RVA: 0x00035145 File Offset: 0x00033345
	[MonoPInvokeCallback(typeof(ListUserDataMetadataCompleteDelegateWrapper.SwigDelegateListUserDataMetadataCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListUserDataMetadataCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400033B RID: 827
	private HandleRef swigCPtr;

	// Token: 0x0400033C RID: 828
	protected static ListUserDataMetadataCompleteDelegateWrapper selfInstance;

	// Token: 0x0400033D RID: 829
	private ListUserDataMetadataCompleteDelegateWrapper.SwigDelegateListUserDataMetadataCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400033E RID: 830
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000380 RID: 896
	// (Invoke) Token: 0x06004716 RID: 18198
	public delegate void SwigDelegateListUserDataMetadataCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
