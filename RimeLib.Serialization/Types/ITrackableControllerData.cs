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
	/// TrackableControllerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ITrackableControllerData :
		IVisualControllerData
	{
		/// <remarks>
		/// TrackableBoneName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "AITrajectory" in Contact.<br/>
		/// </remarks>
		string TrackableBoneName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawAxis: 'TrackableControllerAxisData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Default: 0.0, TrackableRelative: true } in Contact.<br/>
		/// </remarks>
		ITrackableControllerAxisData YawAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchAxis: 'TrackableControllerAxisData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Default: 0.0, TrackableRelative: true } in Contact.<br/>
		/// </remarks>
		ITrackableControllerAxisData PitchAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollAxis: 'TrackableControllerAxisData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Default: 0.0, TrackableRelative: true } in Contact.<br/>
		/// </remarks>
		ITrackableControllerAxisData RollAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOV: 'FOVOverrideVariableData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFOVOverrideVariableData? FOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOVMultiplicatorOptionId: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "FOVMultiplier" in Contact.<br/>
		/// </remarks>
		string FOVMultiplicatorOptionId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOVMultiplicatorCategory: 'ProfileOptionsType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 4 in Contact.<br/>
		/// </remarks>
		ProfileOptionsType FOVMultiplicatorCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'Vec3' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact.<br/>
		/// </remarks>
		IVec3 Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOVBlackboardInsert: 'BlackboardElementInsert' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementInsert? FOVBlackboardInsert
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreFOVMultiplicator: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool IgnoreFOVMultiplicator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
