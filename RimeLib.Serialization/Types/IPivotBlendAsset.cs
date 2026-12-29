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
	/// PivotBlendAsset, declared in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IPivotBlendAsset :
		IBlendAsset
	{
		/// <remarks>
		/// PivotJoint: 'JointMapTemplateIDAsset' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? PivotJoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HipsJoint: 'JointMapTemplateIDAsset' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? HipsJoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Curve: 'PivotBlendCurveType' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in Madden25, Morrison.<br/>
		/// Default: 3 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		PivotBlendCurveType Curve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Settings: 'PivotBlendSettings' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { _field_0xfab91b59: false, _field_0xf01361d8: false, _field_0x70e3a14e: false, RotationY: false, _field_0x8304d0e1: false, _field_0x9cea9c6a: false } in Dingo, { TranslationX: false, TranslationY: false, TranslationZ: false, RotationY: false, FreezeSlave: false, MasterTrajOnly: false } in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, { TranslationX: false, TranslationY: false, TranslationZ: false, RotationY: false, FreezeSlave: false } in Morrison.<br/>
		/// </remarks>
		IPivotBlendSettings Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
