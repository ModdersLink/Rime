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
	/// WarpChildInfoAsset, declared in FC25, FC26, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IWarpChildInfoAsset :
		IAntAsset
	{
		/// <remarks>
		/// TouchPosition: 'Vec3' in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26, Madden25, Morrison.<br/>
		/// </remarks>
		IVec3 TouchPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TouchTime: 'Float32' in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25, Morrison.<br/>
		/// </remarks>
		float TouchTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldHoldPose: 'Boolean' in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Morrison.<br/>
		/// </remarks>
		bool ShouldHoldPose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTouchValid: 'Boolean' in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Morrison.<br/>
		/// </remarks>
		bool IsTouchValid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
