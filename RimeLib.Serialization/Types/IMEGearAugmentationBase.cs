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
	/// MEGearAugmentationBase, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEGearAugmentationBase :
		IMEAugmentationBase
	{
		/// <remarks>
		/// SupportedTypes: 'GearTypeSelector' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Head: true, Chest: true, Shoulders: true, Legs: true } in Contact.<br/>
		/// </remarks>
		IGearTypeSelector SupportedTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
