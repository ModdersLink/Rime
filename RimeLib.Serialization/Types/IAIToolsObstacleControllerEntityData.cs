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
	/// AIToolsObstacleControllerEntityData, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IAIToolsObstacleControllerEntityData :
		IEntityData
	{
		/// <remarks>
		/// TeamData: 'AIToolsObstacleTeamDataAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IAIToolsObstacleTeamDataAsset? TeamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AffectedLayers: 'AIToolsPathfindingLayer[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<AIToolsPathfindingLayer> AffectedLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OwnerTeam: 'TeamId' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		TeamId OwnerTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Penalty: 'AIToolsObstaclePenalty' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 4 in Kingston.<br/>
		/// </remarks>
		AIToolsObstaclePenalty Penalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleFlagsMask: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 4294967295 in Kingston.<br/>
		/// </remarks>
		uint ObstacleFlagsMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledAtStart: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool EnabledAtStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
