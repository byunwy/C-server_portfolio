using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ServerCore
{
	public class Listener
	{
		Socket _listenSocket;
		Func<Session> _sessionFactory;

		public void Init(IPEndPoint endPoint, Func<Session> sessionFactory, int register = 10, int backlog = 100)
		{
			_listenSocket = new Socket(endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
			_sessionFactory += sessionFactory;

			// 문지기 교육
			_listenSocket.Bind(endPoint);

			// 영업 시작
			// backlog : 최대 대기수
			_listenSocket.Listen(backlog);

			for (int i = 0; i < register; i++)
			{
                // 일종의 낚싯대, 벨
                SocketAsyncEventArgs args = new SocketAsyncEventArgs();
				args.Completed += new EventHandler<SocketAsyncEventArgs>(OnAcceptCompleted);
				RegisterAccept(args);
			}
		}

		void RegisterAccept(SocketAsyncEventArgs args)
		{
			args.AcceptSocket = null;

			bool pending = _listenSocket.AcceptAsync(args);

            // pending이 false면
            // 손님이 이미 와있다는 것
            // 따라서 즉시 다음 단계(OnAcceptCompleted)로 넘어감
            if (pending == false)
			{
				OnAcceptCompleted(null, args);
            }

            // pending이true면
            // 손님이 아직 안 옴
            // 비동기(Async) 작업이 예약됨
			// 이제 기다리지 않고 바로 다음 코드로 넘어가서 자기 할 일함
        }

        void OnAcceptCompleted(object sender, SocketAsyncEventArgs args)
		{
			if (args.SocketError == SocketError.Success)
			{
				Session session = _sessionFactory.Invoke();
				session.Start(args.AcceptSocket);
				session.OnConnected(args.AcceptSocket.RemoteEndPoint);
			}

			else
			{
                Console.WriteLine(args.SocketError.ToString());
            }

			// 다시 반복
            RegisterAccept(args);
		}
	}
}
