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
	/// MOHDynamicAimingConstraintsEntityData, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface IMOHDynamicAimingConstraintsEntityData :
		IGameEntityData
	{
		/// <remarks>
		/// AimingConstraints: 'AimingConstraintsData' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAimingConstraintsData AimingConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingConstraintsPriority: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int AimingConstraintsPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
