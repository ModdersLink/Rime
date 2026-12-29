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
	/// WeaponCustomizationConfig, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IWeaponCustomizationConfig
	{
		/// <remarks>
		/// DisallowedFeaturesForNonFactoryPackages: 'PackageCustomizationFeature[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<PackageCustomizationFeature> DisallowedFeaturesForNonFactoryPackages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachmentCategoriesAndAnimationIndices: 'AttachmentCategoriesAndAnimationIndexMapping[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAttachmentCategoriesAndAnimationIndexMapping> AttachmentCategoriesAndAnimationIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisallowedVisualSlotsForNonFactoryPackages: 'MeshSlotCategory[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMeshSlotCategory?> DisallowedVisualSlotsForNonFactoryPackages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowCustomizationWhenFactoryPackageIsLocked: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool AllowCustomizationWhenFactoryPackageIsLocked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
