using System;
using System.Reflection;

namespace PlayFab
{
	// Token: 0x0200003B RID: 59
	public static class WsaReflectionExtensions
	{
		// Token: 0x060003DD RID: 989 RVA: 0x00018ADC File Offset: 0x00016CDC
		public static Delegate CreateDelegate(this MethodInfo methodInfo, Type delegateType, object instance)
		{
			return Delegate.CreateDelegate(delegateType, instance, methodInfo);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00018AE6 File Offset: 0x00016CE6
		public static Type GetTypeInfo(this Type type)
		{
			return type;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00018AE9 File Offset: 0x00016CE9
		public static Type AsType(this Type type)
		{
			return type;
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00018AEC File Offset: 0x00016CEC
		public static string GetDelegateName(this Delegate delegateInstance)
		{
			return delegateInstance.Method.Name;
		}
	}
}
