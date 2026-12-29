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
	/// WheelMaterialLevel, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IWheelMaterialLevel
	{
		/// <remarks>
		/// SlipWheelMaterialPair: 'MaterialDecl' in Excalibur, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Packed: 0 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IMaterialDecl SlipWheelMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpgradeLevelThreshold: 'Float32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Roboto.<br/>
		/// </remarks>
		float UpgradeLevelThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GripWheelMaterialPair: 'MaterialDecl' in Excalibur, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Packed: 0 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IMaterialDecl GripWheelMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
