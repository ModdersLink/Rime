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
	/// WorldData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWorldData :
		ISubWorldData
	{
		/// <summary>
		/// The type of WorldData.ProceduralLevelOwnerAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// string: 'CString' from Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Guid: 'Guid' from Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union ProceduralLevelOwnerAssetUnion(string, Guid);

		/// <summary>
		/// The type of WorldData.RuntimeMaterialGrid, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IMaterialGridData?: 'MaterialGridData' from NFS12, Venice.<br/>
		/// </remarks>
		public union RuntimeMaterialGridUnion(IDataContainer?, IMaterialGridData?);

		/// <remarks>
		/// StaticBundleName: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		string StaticBundleName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProceduralLevelOffset: 'Vec3' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 ProceduralLevelOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerUpdatePassGraph: 'UpdatePassGraph' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IUpdatePassGraph? ServerUpdatePassGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProceduralLevelOwnerAsset: 'CString' in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, 'Guid' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, "00000000-0000-0000-0000-000000000000" in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ProceduralLevelOwnerAssetUnion ProceduralLevelOwnerAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientUpdatePassGraph: 'UpdatePassGraph' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IUpdatePassGraph? ClientUpdatePassGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdatePassAssets: 'UpdatePassAsset[]' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IUpdatePassAsset?> UpdatePassAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldSizeXZ: 'Float32' in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 4096.0 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, 0.0 in Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float WorldSizeXZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldSizeY: 'Float32' in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1024.0 in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float WorldSizeY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDedicatedServerLevel: 'Boolean' in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool IsDedicatedServerLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsProceduralLevel: 'Boolean' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IsProceduralLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Components: 'SubWorldDataComponent[]' in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new IList<ISubWorldDataComponent?> Components
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProceduralLevelLayerAliases: 'ProceduralLevelLayerAlias[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IProceduralLevelLayerAlias> ProceduralLevelLayerAliases
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7be4adf8: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		float _field_0x7be4adf8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x43e63b72: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		float _field_0x43e63b72
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3f4a9ace: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x3f4a9ace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0be2bfd9: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x0be2bfd9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbe22e9c8: 'Guid' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		Guid _field_0xbe22e9c8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe4c79fa9: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0xe4c79fa9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x40a626f7: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x40a626f7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeMaterialGrid: 'DataContainer' in MOHW, 'MaterialGridData' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		new RuntimeMaterialGridUnion RuntimeMaterialGrid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelGraphBuilderAssetGuid: 'Guid' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Madden25.<br/>
		/// </remarks>
		Guid LevelGraphBuilderAssetGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CellSize: 'Vec3' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: { x: 64.0, y: 0.0, z: 64.0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IVec3 CellSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SystemEventSchematicsAsset: 'SchematicsBaseAsset' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		ISchematicsBaseAsset? SystemEventSchematicsAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
