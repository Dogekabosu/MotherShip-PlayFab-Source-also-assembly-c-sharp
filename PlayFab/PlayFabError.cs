using System;
using System.Collections.Generic;
using System.Text;

namespace PlayFab
{
	// Token: 0x02000038 RID: 56
	public class PlayFabError
	{
		// Token: 0x060003D9 RID: 985 RVA: 0x00018929 File Offset: 0x00016B29
		public override string ToString()
		{
			return this.GenerateErrorReport();
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00018934 File Offset: 0x00016B34
		public string GenerateErrorReport()
		{
			if (PlayFabError._tempSb == null)
			{
				PlayFabError._tempSb = new StringBuilder();
			}
			PlayFabError._tempSb.Length = 0;
			if (string.IsNullOrEmpty(this.ErrorMessage))
			{
				PlayFabError._tempSb.Append(this.ApiEndpoint).Append(": ").Append("Http Code: ").Append(this.HttpCode.ToString()).Append("\nHttp Status: ").Append(this.HttpStatus).Append("\nError: ").Append(this.Error.ToString()).Append("\n");
			}
			else
			{
				PlayFabError._tempSb.Append(this.ApiEndpoint).Append(": ").Append(this.ErrorMessage);
			}
			if (this.ErrorDetails != null)
			{
				foreach (KeyValuePair<string, List<string>> keyValuePair in this.ErrorDetails)
				{
					foreach (string value in keyValuePair.Value)
					{
						PlayFabError._tempSb.Append("\n").Append(keyValuePair.Key).Append(": ").Append(value);
					}
				}
			}
			return PlayFabError._tempSb.ToString();
		}

		// Token: 0x040003C6 RID: 966
		public string ApiEndpoint;

		// Token: 0x040003C7 RID: 967
		public int HttpCode;

		// Token: 0x040003C8 RID: 968
		public string HttpStatus;

		// Token: 0x040003C9 RID: 969
		public PlayFabErrorCode Error;

		// Token: 0x040003CA RID: 970
		public string ErrorMessage;

		// Token: 0x040003CB RID: 971
		public Dictionary<string, List<string>> ErrorDetails;

		// Token: 0x040003CC RID: 972
		public object CustomData;

		// Token: 0x040003CD RID: 973
		[ThreadStatic]
		private static StringBuilder _tempSb;
	}
}
