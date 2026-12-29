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
	/// SocketComponentBinding, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Contact, ValueType in DAI, Morrison.<br/>
	/// </remarks>
	public interface ISocketComponentBinding
	{
		/// <remarks>
		/// MirrorGameState: 'AntRef' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, none in Morrison.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, DAI, { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef MirrorGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
