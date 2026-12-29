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
	/// BinauralOutputParamsNodeData, declared in Excalibur, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Morrison.<br/>
	/// </remarks>
	public interface IBinauralOutputParamsNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Output: 'AudioGraphNodeData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodeData? Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableBinaural3D: 'AudioGraphNodePort' in Excalibur, Morrison.<br/>
		/// Flags: Blittable in Excalibur, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort DisableBinaural3D
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
