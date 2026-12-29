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
	/// PrimaryCharacterCameraLocationTransformLayerData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// Default of TransformLayerData.Blendtype: 0 in PVZGW2.<br/>
	/// </remarks>
	public interface IPrimaryCharacterCameraLocationTransformLayerData :
		ITransformLayerData
	{
		/// <remarks>
		/// pivotCamera: 'PivotCharacter' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		PivotCharacter pivotCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// secondaryCharacterBoneToTarget: 'GameplayBones' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 3 in PVZGW2.<br/>
		/// </remarks>
		GameplayBones secondaryCharacterBoneToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// primaryCharacterBoneToTarget: 'GameplayBones' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 3 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		GameplayBones primaryCharacterBoneToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// targetSecondaryCharacter: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool targetSecondaryCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// targetPrimaryCharacter: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool targetPrimaryCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlayerId: 'LocalPlayerId' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 255 in PVZGW3.<br/>
		/// </remarks>
		LocalPlayerId LocalPlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// attachedCharacterBoneToTarget: 'GameplayBones' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 3 in PVZGW3.<br/>
		/// </remarks>
		GameplayBones attachedCharacterBoneToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// targetAttachedCharacter: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool targetAttachedCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
