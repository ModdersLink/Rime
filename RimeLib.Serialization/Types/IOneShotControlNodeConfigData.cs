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
	/// OneShotControlNodeConfigData, declared in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
	/// </remarks>
	public interface IOneShotControlNodeConfigData :
		IAudioGraphNodeConfigData
	{
		/// <remarks>
		/// TriggerConfigs: 'OneShotControlTriggerConfigGroup[]' in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// </remarks>
		IList<IOneShotControlTriggerConfigGroup> TriggerConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
