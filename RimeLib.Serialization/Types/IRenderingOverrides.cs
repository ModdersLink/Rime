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
	/// RenderingOverrides, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, Pamplona, Talladega, Tunguska, Whiteshark, Blittable | Homogeneous | ValueType in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IRenderingOverrides
	{
		/// <summary>
		/// The type of RenderingOverrides.ShadowEnable, which differs between games.
		/// </summary>
		/// <remarks>
		/// BoolOverride: 'BoolOverride' from Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// RenderingOverride: 'RenderingOverride' from Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		public union ShadowEnableUnion(BoolOverride, RenderingOverride);

		/// <summary>
		/// The type of RenderingOverrides.DistantShadowCacheEnable, which differs between games.
		/// </summary>
		/// <remarks>
		/// BoolOverride: 'BoolOverride' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// RenderingOverride: 'RenderingOverride' from Casablanca.<br/>
		/// </remarks>
		public union DistantShadowCacheEnableUnion(BoolOverride, RenderingOverride);

		/// <summary>
		/// The type of RenderingOverrides.SunShadowEnable, which differs between games.
		/// </summary>
		/// <remarks>
		/// BoolOverride: 'BoolOverride' from Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Walrus.<br/>
		/// RenderingOverride: 'RenderingOverride' from Casablanca.<br/>
		/// </remarks>
		public union SunShadowEnableUnion(BoolOverride, RenderingOverride);

		/// <summary>
		/// The type of RenderingOverrides.DynamicReflectionEnable, which differs between games.
		/// </summary>
		/// <remarks>
		/// BoolOverride: 'BoolOverride' from Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// RenderingOverride: 'RenderingOverride' from Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		public union DynamicReflectionEnableUnion(BoolOverride, RenderingOverride);

		/// <summary>
		/// The type of RenderingOverrides.LocalShadowEnable, which differs between games.
		/// </summary>
		/// <remarks>
		/// BoolOverride: 'BoolOverride' from Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Walrus.<br/>
		/// RenderingOverride: 'RenderingOverride' from Casablanca.<br/>
		/// </remarks>
		public union LocalShadowEnableUnion(BoolOverride, RenderingOverride);

		/// <summary>
		/// The type of RenderingOverrides.StaticReflectionEnable, which differs between games.
		/// </summary>
		/// <remarks>
		/// BoolOverride: 'BoolOverride' from Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// RenderingOverride: 'RenderingOverride' from Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		public union StaticReflectionEnableUnion(BoolOverride, RenderingOverride);

		/// <summary>
		/// The type of RenderingOverrides.RootShaderEffect, which differs between games.
		/// </summary>
		/// <remarks>
		/// RenderingOverride: 'RenderingOverride' from Casablanca.<br/>
		/// BoolOverride: 'BoolOverride' from Walrus.<br/>
		/// </remarks>
		public union RootShaderEffectUnion(RenderingOverride, BoolOverride);

		/// <remarks>
		/// HologramColorIndex: 'UInt32' in Beyond, Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint HologramColorIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowEnable: 'BoolOverride' in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'RenderingOverride' in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 3 in Casablanca, Genesis, PVZGW2, Tunguska, Whiteshark, 0 in Contact, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Walrus.<br/>
		/// </remarks>
		ShadowEnableUnion ShadowEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlanarShadowEnable: 'BoolOverride' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		BoolOverride PlanarShadowEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistantShadowCacheEnable: 'BoolOverride' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'RenderingOverride' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 3 in Casablanca, 0 in Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		DistantShadowCacheEnableUnion DistantShadowCacheEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EarlyDistortionBlurEnable: 'BoolOverride' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// </remarks>
		BoolOverride EarlyDistortionBlurEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsStaticInstance: 'BoolOverride' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		BoolOverride IsStaticInstance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowEnable: 'BoolOverride' in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Walrus, 'RenderingOverride' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Kingston, Madden25, Morrison, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 3 in Casablanca, 0 in Contact, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Walrus.<br/>
		/// </remarks>
		SunShadowEnableUnion SunShadowEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicReflectionEnable: 'BoolOverride' in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'RenderingOverride' in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 3 in Casablanca, Genesis, PVZGW2, Tunguska, Whiteshark, 0 in Contact, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Walrus.<br/>
		/// </remarks>
		DynamicReflectionEnableUnion DynamicReflectionEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HologramProjectorIndex: 'UInt32' in Beyond, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Walrus.<br/>
		/// Default: 0 in Incom, 1 in Walrus.<br/>
		/// </remarks>
		uint HologramProjectorIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HologramEnable: 'BoolOverride' in Beyond, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Walrus.<br/>
		/// Default: 0 in Incom, Walrus.<br/>
		/// </remarks>
		BoolOverride HologramEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalShadowEnable: 'BoolOverride' in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Walrus, 'RenderingOverride' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Kingston, Madden25, Morrison, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 3 in Casablanca, 0 in Contact, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Walrus.<br/>
		/// </remarks>
		LocalShadowEnableUnion LocalShadowEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticReflectionEnable: 'BoolOverride' in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'RenderingOverride' in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 3 in Casablanca, Genesis, PVZGW2, Tunguska, Whiteshark, 0 in Contact, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Walrus.<br/>
		/// </remarks>
		StaticReflectionEnableUnion StaticReflectionEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaytraceEnable: 'BoolOverride' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		BoolOverride RaytraceEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaytracedReflectionEnable: 'RenderingOverride' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 3 in Casablanca.<br/>
		/// </remarks>
		RenderingOverride RaytracedReflectionEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderLateEnable: 'RenderingOverride' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 3 in Casablanca.<br/>
		/// </remarks>
		RenderingOverride RenderLateEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootShaderEffect: 'RenderingOverride' in Casablanca, 'BoolOverride' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: 3 in Casablanca, 0 in Walrus.<br/>
		/// </remarks>
		RootShaderEffectUnion RootShaderEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2d86a228: 'BoolOverride' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		BoolOverride _field_0x2d86a228
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa980867c: 'BoolOverride' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		BoolOverride _field_0xa980867c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb97b6974: 'BoolOverride' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		BoolOverride _field_0xb97b6974
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd0814971: 'BoolOverride' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		BoolOverride _field_0xd0814971
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3f8366ce: 'BoolOverride' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		BoolOverride _field_0x3f8366ce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x31dca3cc: 'BoolOverride' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		BoolOverride _field_0x31dca3cc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x46cc7e51: 'BoolOverride' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		BoolOverride _field_0x46cc7e51
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaytraceForceVisibleEnable: 'BoolOverride' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// </remarks>
		BoolOverride RaytraceForceVisibleEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfelizeForGiEnable: 'BoolOverride' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		BoolOverride SurfelizeForGiEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectiveColorGradingEnable: 'BoolOverride' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		BoolOverride SelectiveColorGradingEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectiveColorGradingIndex: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1 in Incom.<br/>
		/// </remarks>
		uint SelectiveColorGradingIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignatureLookStencilEnable: 'BoolOverride' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		BoolOverride SignatureLookStencilEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignatureLookStencilIndex: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1 in Incom.<br/>
		/// </remarks>
		uint SignatureLookStencilIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicDistantShadowCacheEnable: 'BoolOverride' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0 in Incom, Walrus.<br/>
		/// </remarks>
		BoolOverride DynamicDistantShadowCacheEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalShadowCacheEnable: 'BoolOverride' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0 in Incom, Walrus.<br/>
		/// </remarks>
		BoolOverride LocalShadowCacheEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundEnable: 'BoolOverride' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		BoolOverride BackgroundEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HalfResBackgroundEnable: 'BoolOverride' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		BoolOverride HalfResBackgroundEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetingComputerEnable: 'BoolOverride' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		BoolOverride TargetingComputerEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutsideCockpitOverWorldEnable: 'BoolOverride' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		BoolOverride OutsideCockpitOverWorldEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CockpitEnable: 'BoolOverride' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		BoolOverride CockpitEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InCockpitEnable: 'BoolOverride' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		BoolOverride InCockpitEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionMeshEnable: 'BoolOverride' in Incom, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Morrison.<br/>
		/// Default: 0 in Incom, Morrison.<br/>
		/// </remarks>
		BoolOverride OcclusionMeshEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshScatteringOnObjectEnable: 'BoolOverride' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		BoolOverride MeshScatteringOnObjectEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
