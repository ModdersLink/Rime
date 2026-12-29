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
	/// RaceVehicleHealthProfileList, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IRaceVehicleHealthProfileList :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// HealthProfiles: 'RaceVehicleHealthProfileConfigData[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IRaceVehicleHealthProfileConfigData?> HealthProfiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
