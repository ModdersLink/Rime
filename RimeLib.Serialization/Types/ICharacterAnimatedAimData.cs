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
	/// CharacterAnimatedAimData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ICharacterAnimatedAimData :
		IDataContainer
	{
		/// <remarks>
		/// AnimatedAimBinding: 'AnimatedAimBinding' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { AnimatedAimRotationFactor: { AssetRef: null }, AnimatedCameraFactor: { AssetRef: null }, AnimatedCameraAimOverride: { AssetRef: null } } in Glacier, { AnimatedAimRotationFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AnimatedCameraFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AnimatedCameraAimOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Kingston.<br/>
		/// </remarks>
		IAnimatedAimBinding AnimatedAimBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraBoneId: 'ExpressionBoneId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SkeletonID: null, Bone: null } in Glacier.<br/>
		/// </remarks>
		IExpressionBoneId CameraBoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
