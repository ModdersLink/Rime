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
	/// DangerZoneManagerData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IDangerZoneManagerData :
		IEntityData
	{
		/// <remarks>
		/// DynamicDangerZoneData: 'DynamicDangerZoneEntityData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IDynamicDangerZoneEntityData? DynamicDangerZoneData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicDangerZoneObstacleData: 'ObstacleDat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IObstacleDat? DynamicDangerZoneObstacleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
