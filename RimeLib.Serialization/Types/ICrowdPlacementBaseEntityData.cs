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
	/// CrowdPlacementBaseEntityData, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ICrowdPlacementBaseEntityData :
		IEntityData,
		ISpatialEntityData
	{
		/// <summary>
		/// The type of CrowdPlacementBaseEntityData.SnapToTerrain, which differs between games.
		/// </summary>
		/// <remarks>
		/// SnapToTerrainSetting: 'SnapToTerrainSetting' from Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// bool: 'Boolean' from Pamplona.<br/>
		/// </remarks>
		public union SnapToTerrainUnion(SnapToTerrainSetting, bool);

		/// <remarks>
		/// ColorDebugAttractorRegion: 'Vec4' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IVec4 ColorDebugAttractorRegion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgentClassesConfigExternalAdded: 'ArrayOfAgentClassesConfig' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IArrayOfAgentClassesConfig? AgentClassesConfigExternalAdded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgentClassSettings: 'AgentClassSettings[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IAgentClassSettings> AgentClassSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeightSumToClass: 'UInt32[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<uint> WeightSumToClass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubregionBlueprint: 'Blueprint' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IBlueprint? SubregionBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrowdAgentTransferData: 'CrowdAgentTransferData' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		ICrowdAgentTransferData CrowdAgentTransferData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlacementId: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		uint PlacementId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayCastHeight: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		float RayCastHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weight: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		uint Weight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationJitter: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		float RotationJitter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapToTerrain: 'SnapToTerrainSetting' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega, 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Pamplona, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Pamplona.<br/>
		/// </remarks>
		SnapToTerrainUnion SnapToTerrain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayCastLength: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// </remarks>
		float RayCastLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Collate: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		bool Collate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAttractors: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Pamplona, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Pamplona.<br/>
		/// </remarks>
		bool EnableAttractors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTargetTracking: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		bool UseTargetTracking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsRequired: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		bool IsRequired
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowDebugAgentToAttractorPerRegion: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		bool ShowDebugAgentToAttractorPerRegion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultRotation: 'Float32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		float DefaultRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PercentageUsingTargetTracking: 'QualityScalableFloat' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		IQualityScalableFloat PercentageUsingTargetTracking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariationSettings: 'CrowdVariationSettings' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		ICrowdVariationSettings? VariationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseHeadTracking: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: true in Pamplona.<br/>
		/// </remarks>
		bool UseHeadTracking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowBlobWidth: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// </remarks>
		float ShadowBlobWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowBlobHeight: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// </remarks>
		float ShadowBlobHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
