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
	/// TireTrailVehicleComponentData, declared in Contact, Havana, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Havana, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ITireTrailVehicleComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// TireSetData: 'TireTrailConfiguration[]' in Contact, Havana, Tunguska, Warsaw.<br/>
		/// Flags: none in Contact, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ITireTrailConfiguration> TireSetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectParameters: 'EffectParameter[]' in Contact, Tunguska.<br/>
		/// Flags: none in Contact, Tunguska.<br/>
		/// </remarks>
		IList<IEffectParameter?> EffectParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
