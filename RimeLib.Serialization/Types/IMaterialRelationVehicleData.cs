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
	/// MaterialRelationVehicleData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMaterialRelationVehicleData :
		IPhysicsMaterialRelationPropertyData
	{
		/// <summary>
		/// The type of MaterialRelationVehicleData.GroundEffect, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEffectBlueprint?: 'EffectBlueprint' from Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union GroundEffectUnion(IEffectBlueprint?, IDataContainer?);

		/// <summary>
		/// The type of MaterialRelationVehicleData.ChassiEffect, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEffectBlueprint?: 'EffectBlueprint' from Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ChassiEffectUnion(IEffectBlueprint?, IDataContainer?);

		/// <summary>
		/// The type of MaterialRelationVehicleData.TrackEffect, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEffectBlueprint?: 'EffectBlueprint' from Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union TrackEffectUnion(IEffectBlueprint?, IDataContainer?);

		/// <summary>
		/// The type of MaterialRelationVehicleData.WheelEffect, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEffectBlueprint?: 'EffectBlueprint' from Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union WheelEffectUnion(IEffectBlueprint?, IDataContainer?);

		/// <remarks>
		/// GroundEffect: 'EffectBlueprint' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		GroundEffectUnion GroundEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChassiEffect: 'EffectBlueprint' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ChassiEffectUnion ChassiEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackEffect: 'EffectBlueprint' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		TrackEffectUnion TrackEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WheelEffect: 'EffectBlueprint' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		WheelEffectUnion WheelEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3eb57aff: 'EffectBlueprint' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IEffectBlueprint? _field_0x3eb57aff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5c4f081a: 'EffectBlueprint' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IEffectBlueprint? _field_0x5c4f081a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf8b1ac6a: 'EffectBlueprint' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IEffectBlueprint? _field_0xf8b1ac6a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xafa52f94: 'EffectBlueprint' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IEffectBlueprint? _field_0xafa52f94
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleEffectsWetTransition: 'VehicleEffectSet' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: { WheelEffect: null, ContactTrail: null } in Excalibur, Genesis, Jupiter, { ContactTrail: null, WheelEffect: null } in Roboto.<br/>
		/// </remarks>
		IVehicleEffectSet VehicleEffectsWetTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleEffectsWet: 'VehicleEffectSet' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: { WheelEffect: null, ContactTrail: null } in Excalibur, Genesis, Jupiter, { ContactTrail: null, WheelEffect: null } in Roboto.<br/>
		/// </remarks>
		IVehicleEffectSet VehicleEffectsWet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContactTrail: 'RibbonVolumeTemplateData' in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		IRibbonVolumeTemplateData? ContactTrail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionFromMaterialContactTrail: 'RibbonVolumeTemplateData' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IRibbonVolumeTemplateData? TransitionFromMaterialContactTrail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinWheelEffectSpeed: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float MinWheelEffectSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WidthScaleOnSlipAngle: 'Float32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Roboto.<br/>
		/// </remarks>
		float WidthScaleOnSlipAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionEffectEnd: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.9 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float TransitionEffectEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionEffectStart: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.1 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float TransitionEffectStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxWheelEffectSpeed: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 10000.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float MaxWheelEffectSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleEffectsRain: 'VehicleEffectSet' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// Default: { WheelEffect: null, ContactTrail: null } in Genesis, Jupiter.<br/>
		/// </remarks>
		IVehicleEffectSet VehicleEffectsRain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleEffectsRainTransition: 'VehicleEffectSet' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// Default: { WheelEffect: null, ContactTrail: null } in Genesis, Jupiter.<br/>
		/// </remarks>
		IVehicleEffectSet VehicleEffectsRainTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleEffectsSnow: 'VehicleEffectSet' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// Default: { WheelEffect: null, ContactTrail: null } in Genesis, Jupiter.<br/>
		/// </remarks>
		IVehicleEffectSet VehicleEffectsSnow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleEffectsSnowTransition: 'VehicleEffectSet' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// Default: { WheelEffect: null, ContactTrail: null } in Genesis, Jupiter.<br/>
		/// </remarks>
		IVehicleEffectSet VehicleEffectsSnowTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WheelDamagedEffect: 'EffectBlueprint' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IEffectBlueprint? WheelDamagedEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WheelDestroyedEffect: 'EffectBlueprint' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IEffectBlueprint? WheelDestroyedEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactEffect: 'EffectBlueprint' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IEffectBlueprint? ImpactEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrapeEffect: 'EffectBlueprint' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IEffectBlueprint? ScrapeEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BulletEffect: 'EffectBlueprint' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IEffectBlueprint? BulletEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrapeNonContactLifetime: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 1.0 in NFS12.<br/>
		/// </remarks>
		float ScrapeNonContactLifetime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrapeMaxCosineAngle: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 1.0 in NFS12.<br/>
		/// </remarks>
		float ScrapeMaxCosineAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
