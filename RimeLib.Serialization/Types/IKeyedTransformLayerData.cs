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
	/// KeyedTransformLayerData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// Default of TransformLayerData.Blendtype: 0 in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IKeyedTransformLayerData :
		ITransformLayerData
	{
		/// <remarks>
		/// QuatKeyframes: 'QuatKeyframe[]' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<IQuatKeyframe> QuatKeyframes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslationZ: 'FloatTrackData' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IFloatTrackData? TranslationZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationY: 'FloatTrackData' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IFloatTrackData? RotationY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationX: 'FloatTrackData' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IFloatTrackData? RotationX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleZ: 'FloatTrackData' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IFloatTrackData? ScaleZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslationX: 'FloatTrackData' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IFloatTrackData? TranslationX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleY: 'FloatTrackData' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IFloatTrackData? ScaleY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleX: 'FloatTrackData' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IFloatTrackData? ScaleX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslationY: 'FloatTrackData' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IFloatTrackData? TranslationY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationZ: 'FloatTrackData' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IFloatTrackData? RotationZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreInfinityForMinRotation: 'InfinityType' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// </remarks>
		InfinityType PreInfinityForMinRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TempComponents: 'TransformComponents' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		TransformComponents TempComponents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostInfinityForMinRotation: 'InfinityType' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// </remarks>
		InfinityType PostInfinityForMinRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceMinimumRotationPathBetweenKeys: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool ForceMinimumRotationPathBetweenKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf01361d8: 'FloatTrackData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IFloatTrackData? _field_0xf01361d8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8fd3e7f2: 'FloatTrackData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IFloatTrackData? _field_0x8fd3e7f2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd027eaae: 'FloatTrackData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IFloatTrackData? _field_0xd027eaae
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbfde5ef5: 'FloatTrackData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IFloatTrackData? _field_0xbfde5ef5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x70e3a14e: 'FloatTrackData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IFloatTrackData? _field_0x70e3a14e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x029c7f00: 'FloatTrackData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IFloatTrackData? _field_0x029c7f00
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfab91b59: 'FloatTrackData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IFloatTrackData? _field_0xfab91b59
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6ddbdf94: 'FloatTrackData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IFloatTrackData? _field_0x6ddbdf94
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootData: 'PartitionTrackRootData' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IPartitionTrackRootData? RootData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xac4f0ad2: 'InfinityType' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		InfinityType _field_0xac4f0ad2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2afa198a: 'InfinityType' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		InfinityType _field_0x2afa198a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
