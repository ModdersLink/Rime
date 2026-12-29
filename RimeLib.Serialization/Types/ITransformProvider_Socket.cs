///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// TransformProvider_Socket, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface ITransformProvider_Socket :
		ITransformProvider
	{
		/// <summary>
		/// The type of TransformProvider_Socket.Socket, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISocketId: 'SocketId' from Beyond, Contact, Morrison.<br/>
		/// int: 'Int32' from DAI.<br/>
		/// </remarks>
		public union SocketUnion(ISocketId, int);

		/// <remarks>
		/// Socket: 'SocketId' in Beyond, Contact, Morrison, 'Int32' in DAI.<br/>
		/// Flags: none in Beyond, Morrison, Blittable in Contact, Blittable | LayoutImmutable in DAI.<br/>
		/// Default: { SelectedSocket: 0 } in Contact, -1 in DAI, { NameAsset: null, SelectedSocket: 0 } in Morrison.<br/>
		/// </remarks>
		SocketUnion Socket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entity: 'EntityProvider' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IEntityProvider? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SocketId: 'SocketProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ISocketProvider? SocketId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SilentFailOnMissingEntity: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: true in Beyond, Morrison.<br/>
		/// </remarks>
		bool SilentFailOnMissingEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SilentFail: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: false in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool SilentFail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
