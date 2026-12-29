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
	/// AreaInteriorNodeData, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAreaInteriorNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// InteriorMultiplier: 'AudioGraphNodePort' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort InteriorMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteriorProximity: 'AudioGraphNodePort' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort InteriorProximity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
