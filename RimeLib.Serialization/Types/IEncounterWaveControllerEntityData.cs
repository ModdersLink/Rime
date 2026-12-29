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
	/// EncounterWaveControllerEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IEncounterWaveControllerEntityData :
		IEncounterSpawnGroupEntityBaseData
	{
		/// <remarks>
		/// Waves: 'WaveInfo[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IWaveInfo> Waves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
