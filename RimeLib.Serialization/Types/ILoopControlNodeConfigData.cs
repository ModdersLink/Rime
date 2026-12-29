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
	/// LoopControlNodeConfigData, declared in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
	/// </remarks>
	public interface ILoopControlNodeConfigData :
		IAudioGraphNodeConfigData
	{
		/// <remarks>
		/// LoopConfigs: 'LoopControlLoopConfigGroup[]' in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// </remarks>
		IList<ILoopControlLoopConfigGroup?> LoopConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
