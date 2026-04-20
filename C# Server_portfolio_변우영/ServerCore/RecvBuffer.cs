using System;
using System.Collections.Generic;
using System.Text;

namespace ServerCore
{
    // TCP는 데이터를 보낼 때 100바이트를 보냈다고 해서
    // 받는 쪽에서 한 번에 100바이트를 받는다는 보장이 없음
    // 따라서 RecvBuffer는 이렇게 쪼개져서 들어오는 데이터들을 일단 한곳에 모아둠
    public class RecvBuffer
	{
		ArraySegment<byte> _buffer;
		// 커서
		int _readPos;
		int _writePos;

		public RecvBuffer(int bufferSize)
		{
			_buffer = new ArraySegment<byte>(new byte[bufferSize], 0, bufferSize);
		}

        //읽어야 할 데이터의 양 (쓰기 위치 - 읽기 위치)
        public int DataSize { get { return _writePos - _readPos; } }
        // 남은 공간 (전체 크기 - 쓰기 위치)
        public int FreeSize { get { return _buffer.Count - _writePos; } }

        // 현재 읽을 수 있는 데이터가 담긴 실제 영역을 반환
        public ArraySegment<byte> ReadSegment
		{
			get { return new ArraySegment<byte>(_buffer.Array, _buffer.Offset + _readPos, DataSize); }
		}

        // 데이터를 새로 채워 넣을 수 있는 빈 영역을 반환
        public ArraySegment<byte> WriteSegment
		{
			get { return new ArraySegment<byte>(_buffer.Array, _buffer.Offset + _writePos, FreeSize); }
		}

		public void Clean()
		{
			int dataSize = DataSize;

			if (dataSize == 0)
			{
				// 남은 데이터가 없으면 복사하지 않고 커서 위치만 리셋
				_readPos = _writePos = 0;
			}

			else
			{
				// 남은 데이터가 있으면 시작 위치로 복사
				Array.Copy(_buffer.Array, _buffer.Offset + _readPos, _buffer.Array, _buffer.Offset, dataSize);
				_readPos = 0;
				_writePos = dataSize;
			}
		}

		public bool OnRead(int numOfBytes)
		{
			if (numOfBytes > DataSize)
			{
                return false;
            }

            _readPos += numOfBytes;

			return true;
		}

		public bool OnWrite(int numOfBytes)
		{
			if (numOfBytes > FreeSize)
			{
                return false;
            }

            _writePos += numOfBytes;

			return true;
		}
	}
}
