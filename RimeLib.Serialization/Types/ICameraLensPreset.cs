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
	/// CameraLensPreset, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ICameraLensPreset :
		IAsset
	{
		/// <remarks>
		/// VisualEnvironment: 'VisualEnvironmentBlueprint' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVisualEnvironmentBlueprint? VisualEnvironment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultFocalLength: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 35.0 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float DefaultFocalLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultAperture: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 8.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison.<br/>
		/// </remarks>
		float DefaultAperture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableLensBreathing: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool EnableLensBreathing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultLensBreathingScale: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1.0 in Casablanca.<br/>
		/// </remarks>
		float DefaultLensBreathingScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensorWidth: 'Float32' in DAI, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: 36.0 in DAI, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		float SensorWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensorHeight: 'Float32' in DAI, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: 20.25 in DAI, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		float SensorHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe209ddc4: 'EcsRuntimePrefabAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IEcsRuntimePrefabAsset? _field_0xe209ddc4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x78be92cc: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 8.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x78be92cc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xade3e91b: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 35.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xade3e91b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x68c105cd: 'EcsRuntimePrefabAsset' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEcsRuntimePrefabAsset? _field_0x68c105cd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
