using System;
using System.IO;

namespace Ionic.Crc
{
	// Token: 0x02000020 RID: 32
	public class CrcCalculatorStream : Stream, IDisposable
	{
		// Token: 0x06000120 RID: 288 RVA: 0x0000B146 File Offset: 0x00009346
		public CrcCalculatorStream(Stream stream) : this(true, CrcCalculatorStream.UnsetLengthLimit, stream, null)
		{
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000B156 File Offset: 0x00009356
		public CrcCalculatorStream(Stream stream, bool leaveOpen) : this(leaveOpen, CrcCalculatorStream.UnsetLengthLimit, stream, null)
		{
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000B166 File Offset: 0x00009366
		public CrcCalculatorStream(Stream stream, long length) : this(true, length, stream, null)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000B182 File Offset: 0x00009382
		public CrcCalculatorStream(Stream stream, long length, bool leaveOpen) : this(leaveOpen, length, stream, null)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000B19E File Offset: 0x0000939E
		public CrcCalculatorStream(Stream stream, long length, bool leaveOpen, CRC32 crc32) : this(leaveOpen, length, stream, crc32)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000B1BB File Offset: 0x000093BB
		private CrcCalculatorStream(bool leaveOpen, long length, Stream stream, CRC32 crc32)
		{
			this._innerStream = stream;
			this._Crc32 = (crc32 ?? new CRC32());
			this._lengthLimit = length;
			this._leaveOpen = leaveOpen;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000126 RID: 294 RVA: 0x0000B1F2 File Offset: 0x000093F2
		public long TotalBytesSlurped
		{
			get
			{
				return this._Crc32.TotalBytesRead;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000127 RID: 295 RVA: 0x0000B1FF File Offset: 0x000093FF
		public int Crc
		{
			get
			{
				return this._Crc32.Crc32Result;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000128 RID: 296 RVA: 0x0000B20C File Offset: 0x0000940C
		// (set) Token: 0x06000129 RID: 297 RVA: 0x0000B214 File Offset: 0x00009414
		public bool LeaveOpen
		{
			get
			{
				return this._leaveOpen;
			}
			set
			{
				this._leaveOpen = value;
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000B220 File Offset: 0x00009420
		public override int Read(byte[] buffer, int offset, int count)
		{
			int count2 = count;
			if (this._lengthLimit != CrcCalculatorStream.UnsetLengthLimit)
			{
				if (this._Crc32.TotalBytesRead >= this._lengthLimit)
				{
					return 0;
				}
				long num = this._lengthLimit - this._Crc32.TotalBytesRead;
				if (num < (long)count)
				{
					count2 = (int)num;
				}
			}
			int num2 = this._innerStream.Read(buffer, offset, count2);
			if (num2 > 0)
			{
				this._Crc32.SlurpBlock(buffer, offset, num2);
			}
			return num2;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000B28E File Offset: 0x0000948E
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (count > 0)
			{
				this._Crc32.SlurpBlock(buffer, offset, count);
			}
			this._innerStream.Write(buffer, offset, count);
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600012C RID: 300 RVA: 0x0000B2B0 File Offset: 0x000094B0
		public override bool CanRead
		{
			get
			{
				return this._innerStream.CanRead;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600012D RID: 301 RVA: 0x0000B2BD File Offset: 0x000094BD
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600012E RID: 302 RVA: 0x0000B2C0 File Offset: 0x000094C0
		public override bool CanWrite
		{
			get
			{
				return this._innerStream.CanWrite;
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000B2CD File Offset: 0x000094CD
		public override void Flush()
		{
			this._innerStream.Flush();
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000130 RID: 304 RVA: 0x0000B2DA File Offset: 0x000094DA
		public override long Length
		{
			get
			{
				if (this._lengthLimit == CrcCalculatorStream.UnsetLengthLimit)
				{
					return this._innerStream.Length;
				}
				return this._lengthLimit;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000131 RID: 305 RVA: 0x0000B2FB File Offset: 0x000094FB
		// (set) Token: 0x06000132 RID: 306 RVA: 0x0000B308 File Offset: 0x00009508
		public override long Position
		{
			get
			{
				return this._Crc32.TotalBytesRead;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000B30F File Offset: 0x0000950F
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000B316 File Offset: 0x00009516
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000B31D File Offset: 0x0000951D
		void IDisposable.Dispose()
		{
			this.Close();
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000B325 File Offset: 0x00009525
		public override void Close()
		{
			base.Close();
			if (!this._leaveOpen)
			{
				this._innerStream.Close();
			}
		}

		// Token: 0x04000160 RID: 352
		private static readonly long UnsetLengthLimit = -99L;

		// Token: 0x04000161 RID: 353
		internal Stream _innerStream;

		// Token: 0x04000162 RID: 354
		private CRC32 _Crc32;

		// Token: 0x04000163 RID: 355
		private long _lengthLimit = -99L;

		// Token: 0x04000164 RID: 356
		private bool _leaveOpen;
	}
}
