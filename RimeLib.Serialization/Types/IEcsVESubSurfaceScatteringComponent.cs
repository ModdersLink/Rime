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
	/// EcsVESubSurfaceScatteringComponent, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IEcsVESubSurfaceScatteringComponent :
		IEcsComponent
	{
		/// <remarks>
		/// LocalLightTranslucencyEnable: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		bool LocalLightTranslucencyEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Profile0: 'SubSurfaceProfile' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, FC26, Madden25, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Profile1: 'SubSurfaceProfile' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, FC26, Madden25, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Profile2: 'SubSurfaceProfile' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, FC26, Madden25, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Profile3: 'SubSurfaceProfile' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, FC26, Madden25, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Profile4: 'SubSurfaceProfile' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, FC26, Madden25, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Profile5: 'SubSurfaceProfile' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, FC26, Madden25, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Profile6: 'SubSurfaceProfile' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, FC26, Madden25, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProfileOATS: 'SubSurfaceProfile' in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, Madden25, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison.<br/>
		/// </remarks>
		ISubSurfaceProfile ProfileOATS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagOverride0: 'UInt16' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		ushort FieldFlagOverride0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe4b9bc0b: 'SubSurfaceProfile' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0x324427e5: 0.0, RadiusG: 0.563, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, Preset: 1, _field_0xdd2f6444: 1.0, _field_0xb249a76b: 1.0, ScatteringScale: 0.0015, _field_0x3d30997e: 1.0, _field_0x8f7a3cc5: 0.0, _field_0x9c3ffc63: false, TranslucencyEnable: false, _field_0x75d09477: false } in Dingo.<br/>
		/// </remarks>
		ISubSurfaceProfile _field_0xe4b9bc0b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x98113cad: 'SubSurfaceProfile' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0x324427e5: 0.0, RadiusG: 0.563, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, Preset: 1, _field_0xdd2f6444: 1.0, _field_0xb249a76b: 1.0, ScatteringScale: 0.0015, _field_0x3d30997e: 1.0, _field_0x8f7a3cc5: 0.0, _field_0x9c3ffc63: false, TranslucencyEnable: false, _field_0x75d09477: false } in Dingo.<br/>
		/// </remarks>
		ISubSurfaceProfile _field_0x98113cad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xad24fb63: 'SubSurfaceProfile' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0x324427e5: 0.0, RadiusG: 0.563, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, Preset: 1, _field_0xdd2f6444: 1.0, _field_0xb249a76b: 1.0, ScatteringScale: 0.0015, _field_0x3d30997e: 1.0, _field_0x8f7a3cc5: 0.0, _field_0x9c3ffc63: false, TranslucencyEnable: false, _field_0x75d09477: false } in Dingo.<br/>
		/// </remarks>
		ISubSurfaceProfile _field_0xad24fb63
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6d756b5b: 'SubSurfaceProfile' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0x324427e5: 0.0, RadiusG: 0.563, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, Preset: 1, _field_0xdd2f6444: 1.0, _field_0xb249a76b: 1.0, ScatteringScale: 0.0015, _field_0x3d30997e: 1.0, _field_0x8f7a3cc5: 0.0, _field_0x9c3ffc63: false, TranslucencyEnable: false, _field_0x75d09477: false } in Dingo.<br/>
		/// </remarks>
		ISubSurfaceProfile _field_0x6d756b5b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd61cb48f: 'SubSurfaceProfile' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0x324427e5: 0.0, RadiusG: 0.563, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, Preset: 1, _field_0xdd2f6444: 1.0, _field_0xb249a76b: 1.0, ScatteringScale: 0.0015, _field_0x3d30997e: 1.0, _field_0x8f7a3cc5: 0.0, _field_0x9c3ffc63: false, TranslucencyEnable: false, _field_0x75d09477: false } in Dingo.<br/>
		/// </remarks>
		ISubSurfaceProfile _field_0xd61cb48f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb8e5f22a: 'SubSurfaceProfile' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0x324427e5: 0.0, RadiusG: 0.563, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, Preset: 1, _field_0xdd2f6444: 1.0, _field_0xb249a76b: 1.0, ScatteringScale: 0.0015, _field_0x3d30997e: 1.0, _field_0x8f7a3cc5: 0.0, _field_0x9c3ffc63: false, TranslucencyEnable: false, _field_0x75d09477: false } in Dingo.<br/>
		/// </remarks>
		ISubSurfaceProfile _field_0xb8e5f22a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa4aa832a: 'SubSurfaceProfile' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0x324427e5: 0.0, RadiusG: 0.563, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, Preset: 1, _field_0xdd2f6444: 1.0, _field_0xb249a76b: 1.0, ScatteringScale: 0.0015, _field_0x3d30997e: 1.0, _field_0x8f7a3cc5: 0.0, _field_0x9c3ffc63: false, TranslucencyEnable: false, _field_0x75d09477: false } in Dingo.<br/>
		/// </remarks>
		ISubSurfaceProfile _field_0xa4aa832a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x383238dc: 'SubSurfaceProfile' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0x324427e5: 0.0, RadiusG: 0.563, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, Preset: 1, _field_0xdd2f6444: 1.0, _field_0xb249a76b: 1.0, ScatteringScale: 0.0015, _field_0x3d30997e: 1.0, _field_0x8f7a3cc5: 0.0, _field_0x9c3ffc63: false, TranslucencyEnable: false, _field_0x75d09477: false } in Dingo.<br/>
		/// </remarks>
		ISubSurfaceProfile _field_0x383238dc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Profile7: 'SubSurfaceProfile' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in FC26, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
