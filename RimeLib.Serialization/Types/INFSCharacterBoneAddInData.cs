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
	/// NFSCharacterBoneAddInData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface INFSCharacterBoneAddInData :
		IBaseInterfaceAddInData
	{
		/// <remarks>
		/// ExposedPropertyIds: 'UInt32[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<uint> ExposedPropertyIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BonesToExpose: 'GameplayBones[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<GameplayBones> BonesToExpose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Orientation: 'BoneTransformOrientation' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 1 in Excalibur.<br/>
		/// </remarks>
		BoneTransformOrientation Orientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWorldSpace: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: true in Excalibur.<br/>
		/// </remarks>
		bool UseWorldSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
