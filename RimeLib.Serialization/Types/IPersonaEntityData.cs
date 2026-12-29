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
	/// PersonaEntityData, declared in Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IPersonaEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of PersonaEntityData.DefaultPaint, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3: 'Vec3' from Genesis, Roboto.<br/>
		/// ICarCustomizationProperties?: 'CarCustomizationProperties' from Jupiter.<br/>
		/// </remarks>
		public union DefaultPaintUnion(IVec3, ICarCustomizationProperties?);

		/// <summary>
		/// The type of PersonaEntityData.VehicleItemData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRaceVehicleItemData?: 'RaceVehicleItemData' from Genesis.<br/>
		/// IGstControllableItemData?: 'GstControllableItemData' from Roboto.<br/>
		/// </remarks>
		public union VehicleItemDataUnion(IRaceVehicleItemData?, IGstControllableItemData?);

		/// <remarks>
		/// PersonaName: 'CString' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: "Bot" in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string PersonaName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultPaint: 'Vec3' in Genesis, Roboto, 'CarCustomizationProperties' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Roboto, none in Jupiter.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Genesis, Roboto.<br/>
		/// </remarks>
		DefaultPaintUnion DefaultPaint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersonaNameId: 'CString' in Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: "" in Genesis, Roboto.<br/>
		/// </remarks>
		string PersonaNameId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleTags: 'VehicleTag[]' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IList<IVehicleTag?> VehicleTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleItemData: 'RaceVehicleItemData' in Genesis, 'GstControllableItemData' in Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		VehicleItemDataUnion VehicleItemData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleStyle: 'StyleItemData' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IStyleItemData? VehicleStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalItems: 'ItemData[]' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IList<IItemData?> AdditionalItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Performance: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: -1.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float Performance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GripValue: 'UInt32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		uint GripValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideCarColor: 'Boolean' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: false in Genesis, Roboto.<br/>
		/// </remarks>
		bool OverrideCarColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverridePerformance: 'Boolean' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: false in Genesis, Roboto.<br/>
		/// </remarks>
		bool OverridePerformance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideGripValue: 'Boolean' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: false in Genesis, Roboto.<br/>
		/// </remarks>
		bool OverrideGripValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponConfig: 'VehicleWeaponSystemConfiguration' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// Default: { Top: { Blueprint: null, UpgradeLevel: 0, AutoFire: false }, Right: { Blueprint: null, UpgradeLevel: 0, AutoFire: false }, Bottom: { Blueprint: null, UpgradeLevel: 0, AutoFire: false }, Left: { Blueprint: null, UpgradeLevel: 0, AutoFire: false } } in Jupiter.<br/>
		/// </remarks>
		IVehicleWeaponSystemConfiguration WeaponConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManufacturerPaints: 'CarSwatch' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		ICarSwatch? ManufacturerPaints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrengthToughnessMaterial: 'MaterialDecl' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Packed: 0 } in Roboto.<br/>
		/// </remarks>
		IMaterialDecl StrengthToughnessMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterTemplate: 'TemplateItemData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		ITemplateItemData? CharacterTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageGraphs: 'RaceVehicleDamageGraphConfigData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IRaceVehicleDamageGraphConfigData? DamageGraphs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterItemData: 'CharacterItemData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		ICharacterItemData? CharacterItemData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleTemplate: 'TemplateItemData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		ITemplateItemData? VehicleTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthProfile: 'RaceVehicleHealthProfileConfigData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IRaceVehicleHealthProfileConfigData? HealthProfile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpeedMPH: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: -1.0 in Roboto.<br/>
		/// </remarks>
		float MaxSpeedMPH
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatLevel: 'Int32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		int HeatLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Level: 'AILevelType' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		AILevelType Level
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerformanceOffset: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0.0 in Roboto.<br/>
		/// </remarks>
		float PerformanceOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideMaxSpeed: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool OverrideMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
