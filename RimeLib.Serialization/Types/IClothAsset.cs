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
	/// ClothAsset, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IClothAsset :
		IClothBaseAsset,
		IAsset
	{
		/// <remarks>
		/// Aerodynamics: 'SimpleClothAerodynamics' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		new ISimpleClothAerodynamics? Aerodynamics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LRASetup: 'SimpleClothLRASetup' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		new ISimpleClothLRASetup? LRASetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedAnchorControls: 'SimpleClothAdvancedAnchorControls' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		new ISimpleClothAdvancedAnchorControls? AdvancedAnchorControls
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothPointColliders: 'SimpleClothClothPointColliders' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		new ISimpleClothClothPointColliders? ClothPointColliders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedControlParameters: 'SimpleClothAdvancedControlParameters' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		new ISimpleClothAdvancedControlParameters? AdvancedControlParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Anchoring: 'SimpleClothAnchoring' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		new ISimpleClothAnchoring? Anchoring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StandardControlParameters: 'SimpleClothStandardControlParameters' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		new ISimpleClothStandardControlParameters? StandardControlParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SolverControl: 'SimpleClothSolverControl' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		new ISimpleClothSolverControl? SolverControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeRigBoneCount: 'UInt32' in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		new uint RuntimeRigBoneCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableClothAssetSimParams: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		new bool EnableClothAssetSimParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshSectionMappings: 'ClothSectionMapping[]' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IClothSectionMapping> MeshSectionMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HavokClothResource: 'ResourceRef' in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ResourceRef HavokClothResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatesSetup: 'ClothStatesSetup' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { States: null, StatesTransitionLookups: null, StatesTransitions: null, EmptyState: 0, FullSkinStates: null } in Casablanca, Contact, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, { States: null, StatesTransitionLookups: null, StatesTransitions: null, EmptyState: 0 } in Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IClothStatesSetup StatesSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayBufferIndices: 'UInt32[]' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<uint> DisplayBufferIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneIndexLookup: 'UInt32[]' in Casablanca, Contact, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IList<uint> BoneIndexLookup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulatedAndParentBonesLookup: 'UInt32[]' in Casablanca, Contact, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IList<uint> SimulatedAndParentBonesLookup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsedBySimulation: 'Boolean[]' in Casablanca, Contact, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IList<bool> UsedBySimulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothAssetResource: 'ResourceRef' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// </remarks>
		new ResourceRef ClothAssetResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf6f7ccd2: '_type_0x147f8176' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0xbb415006: 0, _field_0x53aa30e8: 0 } in Dingo.<br/>
		/// </remarks>
		I_type_0x147f8176 _field_0xf6f7ccd2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x14a4399b: '_type_0x304ae9f6' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { _field_0xdc5921ae: 0, _field_0x6458a58b: 0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		I_type_0x304ae9f6 _field_0x14a4399b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyMesh: 'MeshBaseAsset' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		new IMeshBaseAsset? BodyMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneTable: 'ClothBoneTableEntry[]' in Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: none in Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IList<IClothBoneTableEntry> BoneTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindStrengthEnvelope: 'Vec4' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in Morrison.<br/>
		/// </remarks>
		IVec4 WindStrengthEnvelope
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HolsterColliders: 'Int32[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<int> HolsterColliders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindStrengthEnvelopeMaximum: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 15.0 in Morrison.<br/>
		/// </remarks>
		float WindStrengthEnvelopeMaximum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VectorFieldTags: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		uint VectorFieldTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
