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
	/// DiceCapsulePhysicsComponentData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceCapsulePhysicsComponentData :
		IDicePhysicsComponentData
	{
		/// <remarks>
		/// BoundingBoxPaddings: 'FBCharacterStateTypeBoundingBoxPaddingData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IFBCharacterStateTypeBoundingBoxPaddingData> BoundingBoxPaddings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterSimulationData: 'DiceCharacterSimulationComponentBaseData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceCharacterSimulationComponentBaseData? CharacterSimulationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseInfo: 'FBCharacterPoseInfoData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IFBCharacterPoseInfoData?> PoseInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsActionMappings: 'PhysicsActionInfo[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPhysicsActionInfo> PhysicsActionMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierBoundingBoxShapeData: 'SoldierBoundingBoxShapeData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { ShapePreset: 2049934899, MaterialPair: { Packed: 0 } } in Glacier.<br/>
		/// </remarks>
		ISoldierBoundingBoxShapeData SoldierBoundingBoxShapeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirectionalDriveDisplacementModifierOnPlatform: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float DirectionalDriveDisplacementModifierOnPlatform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PushableObjectMass: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 100.0 in Glacier.<br/>
		/// </remarks>
		float PushableObjectMass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreateBoundingBoxShape: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool CreateBoundingBoxShape
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
