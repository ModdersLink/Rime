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
	/// LevelDescriptionNodeData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ILevelDescriptionNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// IsF2P: 'AudioGraphNodePort' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Glacier.<br/>
		/// </remarks>
		IAudioGraphNodePort IsF2P
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
