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
	/// HiveMindSettingsDataAsset, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IHiveMindSettingsDataAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// BioMineTargetLocations: 'BlackboardKey[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IBlackboardKey?> BioMineTargetLocations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvalidDistanceFromPlayer: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 5.0 in Beyond.<br/>
		/// </remarks>
		float InvalidDistanceFromPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
