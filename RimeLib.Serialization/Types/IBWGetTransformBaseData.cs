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
	/// BWGetTransformBaseData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IBWGetTransformBaseData :
		IEntityData
	{
		/// <summary>
		/// The type of BWGetTransformBaseData.AttachPoint, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISocketId: 'SocketId' from Contact.<br/>
		/// int: 'Int32' from DAI.<br/>
		/// </remarks>
		public union AttachPointUnion(ISocketId, int);

		/// <remarks>
		/// AttachPoint: 'SocketId' in Contact, 'Int32' in DAI.<br/>
		/// Flags: Blittable in Contact, Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		AttachPointUnion AttachPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateEveryFrame: 'Boolean' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool UpdateEveryFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
