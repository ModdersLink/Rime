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
	/// AimConstraintEIAddInData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAimConstraintEIAddInData :
		IEIAddInData
	{
		/// <remarks>
		/// DefaultAimingConstraints: 'AimingConstraintsData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MinPitch: -45.0, MaxPitch: 45.0, MinYaw: -180.0, MaxYaw: 180.0 } in Glacier.<br/>
		/// </remarks>
		IAimingConstraintsData DefaultAimingConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConstraintPriority: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 10 in Glacier.<br/>
		/// </remarks>
		int ConstraintPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableRelativeFollowTransformYaw: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool EnableRelativeFollowTransformYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableRelativeFollowTransformPitch: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool EnableRelativeFollowTransformPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
