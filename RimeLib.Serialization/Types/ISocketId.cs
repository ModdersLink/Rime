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
	/// SocketId, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Morrison, Blittable | ValueType in Contact.<br/>
	/// </remarks>
	public interface ISocketId
	{
		/// <remarks>
		/// NameAsset: 'SocketNameAsset' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Homogeneous in Morrison.<br/>
		/// </remarks>
		ISocketNameAsset? NameAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedSocket: 'Int32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0 in Contact, Morrison.<br/>
		/// </remarks>
		int SelectedSocket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
