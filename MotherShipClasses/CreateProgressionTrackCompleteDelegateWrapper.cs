using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000055 RID: 85
public class CreateProgressionTrackCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600047E RID: 1150 RVA: 0x0000EE38 File Offset: 0x0000D038
	internal CreateProgressionTrackCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateProgressionTrackCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600047F RID: 1151 RVA: 0x0000EE54 File Offset: 0x0000D054
	internal static HandleRef getCPtr(CreateProgressionTrackCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000480 RID: 1152 RVA: 0x0000EE6B File Offset: 0x0000D06B
	internal static HandleRef swigRelease(CreateProgressionTrackCompleteDelegateWrapper obj)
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

	// Token: 0x06000481 RID: 1153 RVA: 0x0000EEA4 File Offset: 0x0000D0A4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateProgressionTrackCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000482 RID: 1154 RVA: 0x0000EF24 File Offset: 0x0000D124
	public CreateProgressionTrackCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateProgressionTrackCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000483 RID: 1155 RVA: 0x0000EF45 File Offset: 0x0000D145
	private void SwigDirectorConnect()
	{
		CreateProgressionTrackCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateProgressionTrackCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateProgressionTrackCompleteDelegateWrapper.SwigDelegateCreateProgressionTrackCompleteDelegateWrapper_0(CreateProgressionTrackCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateProgressionTrackCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000484 RID: 1156 RVA: 0x0000EF84 File Offset: 0x0000D184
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateProgressionTrackCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000485 RID: 1157 RVA: 0x0000F051 File Offset: 0x0000D251
	[MonoPInvokeCallback(typeof(CreateProgressionTrackCompleteDelegateWrapper.SwigDelegateCreateProgressionTrackCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateProgressionTrackCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040000DC RID: 220
	private HandleRef swigCPtr;

	// Token: 0x040000DD RID: 221
	protected static CreateProgressionTrackCompleteDelegateWrapper selfInstance;

	// Token: 0x040000DE RID: 222
	private CreateProgressionTrackCompleteDelegateWrapper.SwigDelegateCreateProgressionTrackCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040000DF RID: 223
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000317 RID: 791
	// (Invoke) Token: 0x0600455C RID: 17756
	public delegate void SwigDelegateCreateProgressionTrackCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
