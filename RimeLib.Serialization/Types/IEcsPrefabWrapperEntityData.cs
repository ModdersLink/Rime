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
	/// EcsPrefabWrapperEntityData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IEcsPrefabWrapperEntityData :
		ISpatialEntityData,
		IEntityData
	{
		/// <summary>
		/// The type of EcsPrefabWrapperEntityData.OwnedEcsPrefab, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEcsPrefabAssetBase?: 'EcsPrefabAssetBase' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// IEcsPrefabAsset?: 'EcsPrefabAsset' from Talladega.<br/>
		/// </remarks>
		public union OwnedEcsPrefabUnion(IEcsPrefabAssetBase?, IEcsPrefabAsset?);

		/// <remarks>
		/// OwnedEcsPrefab: 'EcsPrefabAssetBase' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, 'EcsPrefabAsset' in Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		OwnedEcsPrefabUnion OwnedEcsPrefab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 2 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Talladega.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EcsPrefab: 'EcsPrefabAsset' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IEcsPrefabAsset? EcsPrefab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
