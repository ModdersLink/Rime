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
	/// TweenTrackData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ITweenTrackData :
		ITweenBaseTrackData
	{
		/// <remarks>
		/// Tween: 'TweenData' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { Target: { FieldRef: { Hashes: null }, ComponentGuid: "00000000-0000-0000-0000-000000000000" }, Start: { Value: null, BoundsRule: 0, IsRelative: false }, End: { Value: null, BoundsRule: 1, IsRelative: false }, LoopBoundsRule: 1, Duration: 1.0, StartDelay: 0.0, LoopDelay: 0.0, InterpolationType: 0, LoopCount: 0, InterpolationMode: 2, Reverse: false, LoopYoyo: false, LoopInfinite: false, Looping: false } in FC25, { Target: { FieldRef: { Hashes: null }, ComponentGuid: "00000000-0000-0000-0000-000000000000" }, Start: { Value: null, BoundsRule: 0, IsRelative: false }, End: { Value: null, BoundsRule: 1, IsRelative: false }, ExecutionDescriptor: null, LoopDelay: 0.0, Duration: 1.0, LoopBoundsRule: 1, StartDelay: 0.0, InterpolationType: 0, LoopCount: 0, InterpolationMode: 2, Looping: false, LoopYoyo: false, LoopInfinite: false, Reverse: false } in FC26.<br/>
		/// </remarks>
		ITweenData Tween
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
