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
	/// BFAINavObstacleSpawnerComponentData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IBFAINavObstacleSpawnerComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// NavObstacle: 'BFAINavObstacleEntityData' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IBFAINavObstacleEntityData? NavObstacle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavObstacleManagesItsOwnLifeTime: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool NavObstacleManagesItsOwnLifeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
