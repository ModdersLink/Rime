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
	/// AssetListParserEntry, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IAssetListParserEntry :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// Output: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
