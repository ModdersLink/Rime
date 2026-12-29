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
	/// CreatureFootplantEffectComponentData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ICreatureFootplantEffectComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// FootMaterialPair: 'MaterialDecl' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Packed: 0 } in DAI.<br/>
		/// </remarks>
		IMaterialDecl FootMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightOverGroundThreshold: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.06 in DAI.<br/>
		/// </remarks>
		float HeightOverGroundThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FootPlantingPointerAsset: 'AntRef' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in DAI.<br/>
		/// </remarks>
		IAntRef FootPlantingPointerAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LodDistance: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 20.0 in DAI.<br/>
		/// </remarks>
		float LodDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsQuadruped: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool IsQuadruped
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
