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
	/// SensingManagerEntityData, declared in Contact, Glacier, MOHW, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Glacier, MOHW, Venice.<br/>
	/// </remarks>
	public interface ISensingManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// SenseTerrainAreas: 'SensingSphere[]' in Contact, MOHW, Venice.<br/>
		/// Flags: none in Contact, MOHW, Venice.<br/>
		/// </remarks>
		IList<ISensingSphere> SenseTerrainAreas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Settings: 'AISettingsData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IAISettingsData? Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeBetweenReadinessUpdates: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2.0 in Contact.<br/>
		/// </remarks>
		float TimeBetweenReadinessUpdates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerTeamId: 'TeamId' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2 in Contact.<br/>
		/// </remarks>
		TeamId PlayerTeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTerrainBlockingVision: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool IsTerrainBlockingVision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensingManagerSettings: 'SensingManagerSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISensingManagerSettings? SensingManagerSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
