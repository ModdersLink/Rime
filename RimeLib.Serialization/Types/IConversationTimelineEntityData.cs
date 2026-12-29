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
	/// ConversationTimelineEntityData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// Default of TimelineEntityData.Realm: 2 in Contact, DAI.<br/>
	/// Default of TimelineEntityData.DeltaTimeClock: 2 in Contact.<br/>
	/// </remarks>
	public interface IConversationTimelineEntityData :
		ITimelineEntityData
	{
		/// <remarks>
		/// AdvanceCondition: 'AdvanceCondition' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		AdvanceCondition AdvanceCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingPositionOverride: 'Vec3' in Contact, DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact, DAI.<br/>
		/// </remarks>
		IVec3 StreamingPositionOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreezeFramesOnFinish: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint FreezeFramesOnFinish
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeakerTrack: 'EntityTrackBaseData' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IEntityTrackBaseData? SpeakerTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListenerTrack: 'EntityTrackBaseData' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IEntityTrackBaseData? ListenerTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultCameraTrack: 'CameraDirectorTrackBaseData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICameraDirectorTrackBaseData? DefaultCameraTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OwningPerformance: 'PerformancePrefabBlueprint' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IPerformancePrefabBlueprint? OwningPerformance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOrphaned: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool IsOrphaned
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TracksNeedingAdjustedStop: 'EntityTrackData[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IEntityTrackData?> TracksNeedingAdjustedStop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
