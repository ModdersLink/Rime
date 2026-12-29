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
	/// RelativeIKEntryTrackKeyframe, declared in FC25, FC26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Morrison.<br/>
	/// </remarks>
	public interface IRelativeIKEntryTrackKeyframe :
		ITimelineKeyframeData
	{
		/// <remarks>
		/// RelativeJoint: 'NamedGuid' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// Default: { Name: "", Guid: "00000000-0000-0000-0000-000000000000" } in FC25, FC26, Morrison.<br/>
		/// </remarks>
		INamedGuid RelativeJoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PullJoint: 'NamedGuid' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// Default: { Name: "", Guid: "00000000-0000-0000-0000-000000000000" } in FC25, FC26, Morrison.<br/>
		/// </remarks>
		INamedGuid PullJoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelativeActor: 'NamedGuidSet' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// Default: { Name: "", Guids: null } in FC25, FC26, { Guids: null, Name: "" } in Morrison.<br/>
		/// </remarks>
		INamedGuidSet RelativeActor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelativeIKBinding: 'RelativeIKBinding' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IRelativeIKBinding? RelativeIKBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PullPercent: 'PercentVec3' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable in FC25, FC26, Morrison.<br/>
		/// Default: { Z: 0.0, X: 0.0, Y: 0.0 } in FC25, FC26, { Z: 0.0, Y: 0.0, X: 0.0 } in Morrison.<br/>
		/// </remarks>
		IPercentVec3 PullPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Time: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Length: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float Length
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThisActorGameStateIndex: 'Int32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: -1 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		int ThisActorGameStateIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalOffsetBias: 'RelativeIKEntryVerticalBias' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		RelativeIKEntryVerticalBias VerticalOffsetBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalOffsetOwnership: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.5 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float VerticalOffsetOwnership
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendOutTime: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float BlendOutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalOffsetWeight: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.5 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float VerticalOffsetWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendInTime: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float BlendInTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelativeActorGameStateIndex: 'Int32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: -1 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		int RelativeActorGameStateIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
