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
	/// PedestalWithLookAtCompositionControllerData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IPedestalWithLookAtCompositionControllerData :
		ICameraControllerData
	{
		/// <remarks>
		/// DynamicAnchorCharacter: 'DynamicCameraLinearTransform' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { Value: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, Variable: null } in FC25, FC26.<br/>
		/// </remarks>
		IDynamicCameraLinearTransform DynamicAnchorCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicFocusCharacterTarget: 'DynamicCameraLinearTransform' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { Value: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, Variable: null } in FC25, FC26.<br/>
		/// </remarks>
		IDynamicCameraLinearTransform DynamicFocusCharacterTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weight: 'DynamicCameraFloat' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { Variable: null, Value: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IDynamicCameraFloat Weight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetCharacterStandingHeight: 'DynamicCameraFloat' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { Variable: null, Value: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IDynamicCameraFloat TargetCharacterStandingHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorCharacterStandingHeight: 'DynamicCameraFloat' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { Variable: null, Value: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IDynamicCameraFloat AnchorCharacterStandingHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
