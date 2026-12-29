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
	/// TrackableChimeraBehaviorData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ITrackableChimeraBehaviorData :
		IChimeraBehaviorData
	{
		/// <remarks>
		/// TrackableName: 'CString' in Beyond.<br/>
		/// Flags: LayoutImmutable in Beyond.<br/>
		/// Default: "" in Beyond.<br/>
		/// </remarks>
		string TrackableName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackableNameHash: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		uint TrackableNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollAxis: 'TrackableChimeraBehaviorAxisData' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { TrackableRelative: true } in Beyond.<br/>
		/// </remarks>
		ITrackableChimeraBehaviorAxisData RollAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchAxis: 'TrackableChimeraBehaviorAxisData' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { TrackableRelative: true } in Beyond.<br/>
		/// </remarks>
		ITrackableChimeraBehaviorAxisData PitchAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTrackable: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool DefaultTrackable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawAxis: 'TrackableChimeraBehaviorAxisData' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { TrackableRelative: true } in Beyond.<br/>
		/// </remarks>
		ITrackableChimeraBehaviorAxisData YawAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
