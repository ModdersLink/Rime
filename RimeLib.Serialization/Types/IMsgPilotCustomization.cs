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
	/// MsgPilotCustomization, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Incom.<br/>
	/// </remarks>
	public interface IMsgPilotCustomization
	{
		/// <remarks>
		/// Configs: 'UInt32[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<uint> Configs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PilotKitId: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint PilotKitId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
