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
	/// EcsMeshComponent, declared in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IEcsMeshComponent :
		IEcsComponent
	{
		/// <summary>
		/// The type of EcsMeshComponent.MeshAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMeshBaseAsset?: 'MeshBaseAsset' from Kingston.<br/>
		/// IMeshAsset?: 'MeshAsset' from Talladega.<br/>
		/// </remarks>
		public union MeshAssetUnion(IMeshBaseAsset?, IMeshAsset?);

		/// <remarks>
		/// EcsMeshComponentAsset: 'EcsMeshComponentAsset' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IEcsMeshComponentAsset? EcsMeshComponentAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtendableStoragePrototype: 'EcsPropertyBagEdit' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: AlwaysPersist | Exposed in Beyond, Excalibur, Morrison.<br/>
		/// Default: { Values: null, EditType: 0 } in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IEcsPropertyBagEdit ExtendableStoragePrototype
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshAsset: 'MeshBaseAsset' in Kingston, 'MeshAsset' in Talladega.<br/>
		/// Flags: none in Kingston, Talladega.<br/>
		/// </remarks>
		MeshAssetUnion MeshAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshVariation: 'EcsPropertyBagEdit' in Kingston, Talladega.<br/>
		/// Flags: none in Kingston, Talladega.<br/>
		/// Default: { Values: null, EditType: 0 } in Kingston, Talladega.<br/>
		/// </remarks>
		IEcsPropertyBagEdit MeshVariation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartBoundingBoxes: 'AxisAlignedBox[]' in Kingston, Talladega.<br/>
		/// Flags: none in Kingston, Talladega.<br/>
		/// </remarks>
		IList<IAxisAlignedBox> PartBoundingBoxes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mesh: 'MeshHandle' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IMeshHandle Mesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Model: 'ModelHandle' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IModelHandle Model
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
