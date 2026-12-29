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
	/// CareerModeInfo, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface ICareerModeInfo :
		IAsset
	{
		/// <remarks>
		/// PlaylistSet: 'PlaylistSet' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IPlaylistSet? PlaylistSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinishPositionScoring: 'UInt32[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<uint> FinishPositionScoring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DnfPositionScoring: 'UInt32[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<uint> DnfPositionScoring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaylistObjectivesXPCategory: 'XPBonusCategory' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IXPBonusCategory? PlaylistObjectivesXPCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollingStartBehaviour: 'BehaviourTreeData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IBehaviourTreeData? RollingStartBehaviour
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RacingBehaviour: 'BehaviourTreeData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IBehaviourTreeData? RacingBehaviour
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostRaceBehaviour: 'BehaviourTreeData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IBehaviourTreeData? PostRaceBehaviour
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultActor: 'AIActorBlueprint' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IAIActorBlueprint? DefaultActor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
