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
	/// EquipmentCustomizationPointSelectable, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IEquipmentCustomizationPointSelectable :
		IEquipmentCustomizationPoint
	{
		/// <remarks>
		/// DescriptionBehavior: 'EquipmentCustomizationPointDescriptionBehavior' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IEquipmentCustomizationPointDescriptionBehavior? DescriptionBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UISelectionOffset: 'LinearTransform' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// </remarks>
		ILinearTransform UISelectionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnviewedPointBehavior: 'EquipmentCustomizationUnviewedPointBehavior' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IEquipmentCustomizationUnviewedPointBehavior? UnviewedPointBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibilityConeHalfAngle: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// </remarks>
		float VisibilityConeHalfAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseVisibilityCone: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// </remarks>
		bool UseVisibilityCone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIMirrored: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// </remarks>
		bool UIMirrored
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
