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
	/// CinematicSequenceShotData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface ICinematicSequenceShotData
	{
		/// <remarks>
		/// ShotLogicPin: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string ShotLogicPin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShotName: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string ShotName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShotTimelines: 'CinematicSequenceTimelineData[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICinematicSequenceTimelineData> ShotTimelines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoopLogicCount: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int LoopLogicCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoopCondition: 'LoopCondition' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		LoopCondition LoopCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShotAction: 'CinematicSequenceShotAction' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		CinematicSequenceShotAction ShotAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetRequestBlockingSetting: 'SetRequestBlockingSetting' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		SetRequestBlockingSetting SetRequestBlockingSetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetRequest: 'CinematicDynamicSets' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		CinematicDynamicSets SetRequest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
