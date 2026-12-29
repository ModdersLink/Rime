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
	/// SubSurfaceScatteringComponentData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISubSurfaceScatteringComponentData :
		IVisualEnvironmentComponentData
	{
		/// <remarks>
		/// Profile3: 'SubSurfaceProfile' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, Pamplona, Talladega, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { Preset: 1, ScatteringScale: 0.0015, ScatteringSpikeAmount: 0.4, RadiusR: 1.0, RadiusG: 0.563, RadiusB: 0.355, TranslucencyScale: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, FC26, Kingston, Madden25, Talladega, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison, { RadiusR: 1.0, ScatteringSpikeAmount: 0.4, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyScale: 1.0, Preset: 1, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in PVZGW3, { TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, RadiusR: 1.0, TranslucencyMultiplier: 1.0, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, Preset: 1, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Roboto.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProfileOATS: 'SubSurfaceProfile' in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, Excalibur, FC25, Genesis, Kingston, Madden25, Morrison, PVZGW2, Pamplona, Talladega, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { Preset: 1, ScatteringScale: 0.0015, ScatteringSpikeAmount: 0.4, RadiusR: 1.0, RadiusG: 0.563, RadiusB: 0.355, TranslucencyScale: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, Kingston, Madden25, Talladega, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison, { RadiusR: 1.0, ScatteringSpikeAmount: 0.4, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyScale: 1.0, Preset: 1, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in PVZGW3, { TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, RadiusR: 1.0, TranslucencyMultiplier: 1.0, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, Preset: 1, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Roboto.<br/>
		/// </remarks>
		ISubSurfaceProfile ProfileOATS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Profile6: 'SubSurfaceProfile' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, Pamplona, Talladega, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { Preset: 1, ScatteringScale: 0.0015, ScatteringSpikeAmount: 0.4, RadiusR: 1.0, RadiusG: 0.563, RadiusB: 0.355, TranslucencyScale: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, FC26, Kingston, Madden25, Talladega, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison, { RadiusR: 1.0, ScatteringSpikeAmount: 0.4, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyScale: 1.0, Preset: 1, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in PVZGW3, { TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, RadiusR: 1.0, TranslucencyMultiplier: 1.0, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, Preset: 1, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Roboto.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Profile1: 'SubSurfaceProfile' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, Pamplona, Talladega, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { Preset: 1, ScatteringScale: 0.0015, ScatteringSpikeAmount: 0.4, RadiusR: 1.0, RadiusG: 0.563, RadiusB: 0.355, TranslucencyScale: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, FC26, Kingston, Madden25, Talladega, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison, { RadiusR: 1.0, ScatteringSpikeAmount: 0.4, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyScale: 1.0, Preset: 1, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in PVZGW3, { TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, RadiusR: 1.0, TranslucencyMultiplier: 1.0, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, Preset: 1, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Roboto.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Profile5: 'SubSurfaceProfile' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, Pamplona, Talladega, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { Preset: 1, ScatteringScale: 0.0015, ScatteringSpikeAmount: 0.4, RadiusR: 1.0, RadiusG: 0.563, RadiusB: 0.355, TranslucencyScale: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, FC26, Kingston, Madden25, Talladega, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison, { RadiusR: 1.0, ScatteringSpikeAmount: 0.4, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyScale: 1.0, Preset: 1, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in PVZGW3, { TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, RadiusR: 1.0, TranslucencyMultiplier: 1.0, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, Preset: 1, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Roboto.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Profile0: 'SubSurfaceProfile' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, Pamplona, Talladega, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { Preset: 1, ScatteringScale: 0.0015, ScatteringSpikeAmount: 0.4, RadiusR: 1.0, RadiusG: 0.563, RadiusB: 0.355, TranslucencyScale: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, FC26, Kingston, Madden25, Talladega, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison, { RadiusR: 1.0, ScatteringSpikeAmount: 0.4, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyScale: 1.0, Preset: 1, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in PVZGW3, { TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, RadiusR: 1.0, TranslucencyMultiplier: 1.0, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, Preset: 1, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Roboto.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Profile2: 'SubSurfaceProfile' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, Pamplona, Talladega, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { Preset: 1, ScatteringScale: 0.0015, ScatteringSpikeAmount: 0.4, RadiusR: 1.0, RadiusG: 0.563, RadiusB: 0.355, TranslucencyScale: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, FC26, Kingston, Madden25, Talladega, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison, { RadiusR: 1.0, ScatteringSpikeAmount: 0.4, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyScale: 1.0, Preset: 1, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in PVZGW3, { TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, RadiusR: 1.0, TranslucencyMultiplier: 1.0, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, Preset: 1, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Roboto.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Profile4: 'SubSurfaceProfile' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, Pamplona, Talladega, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Preset: 1, TranslucencyShadowBias: 0.0, RadiusR: 1.0, RadiusB: 0.355, RadiusG: 0.563, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, TranslucencyScale: 1.0, ScatteringSamples: 8, ScatteringSpikeAmount: 0.4, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Beyond, { Preset: 1, ScatteringScale: 0.0015, ScatteringSpikeAmount: 0.4, RadiusR: 1.0, RadiusG: 0.563, RadiusB: 0.355, TranslucencyScale: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Excalibur, FC25, FC26, Kingston, Madden25, Talladega, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier, { RadiusR: 1.0, TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, Preset: 1, TranslucencyMultiplier: 1.0, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, ScatteringScale: 0.0015, RadiusB: 0.355, ScatteringSpikeAmount: 0.4, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Morrison, { RadiusR: 1.0, ScatteringSpikeAmount: 0.4, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyScale: 1.0, Preset: 1, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyBaseColorAmount: 0.0, TranslucencyShadowBias: 0.0, ScatteringEnable: false, TranslucencyEnable: false, AutomaticThicknessEnable: false } in PVZGW3, { TranslucencyScale: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, RadiusR: 1.0, TranslucencyMultiplier: 1.0, ScatteringScale: 0.0015, RadiusG: 0.563, TranslucencyBaseColorAmount: 0.0, Preset: 1, TranslucencyEnable: false, AutomaticThicknessEnable: false, ScatteringEnable: false } in Roboto.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagOverride0: 'UInt16' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ushort FieldFlagOverride0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLightTranslucencyEnable: 'Boolean' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool LocalLightTranslucencyEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimpleSssColor: 'Vec3' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { x: 0.2, y: 0.1, z: 0.05 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IVec3 SimpleSssColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimpleSssRolloffKeyLight: 'Float32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.33 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SimpleSssRolloffKeyLight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimpleSssRolloffLocalLight: 'Float32' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SimpleSssRolloffLocalLight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat0Width: 'Vec3' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in DAI, Jupiter, PVZGW1, Warsaw, { x: 3.0, y: 1.41, z: 0.53 } in Havana.<br/>
		/// </remarks>
		IVec3 AdvancedSssMat0Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat1Width: 'Vec3' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in DAI, Jupiter, PVZGW1, Warsaw, { x: 3.0, y: 1.41, z: 0.53 } in Havana.<br/>
		/// </remarks>
		IVec3 AdvancedSssMat1Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat2Width: 'Vec3' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in DAI, Jupiter, PVZGW1, Warsaw, { x: 3.0, y: 1.41, z: 0.53 } in Havana.<br/>
		/// </remarks>
		IVec3 AdvancedSssMat2Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat3Width: 'Vec3' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in DAI, Jupiter, PVZGW1, Warsaw, { x: 3.0, y: 1.41, z: 0.53 } in Havana.<br/>
		/// </remarks>
		IVec3 AdvancedSssMat3Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat4Width: 'Vec3' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in DAI, Jupiter, PVZGW1, Warsaw, { x: 1.5, y: 1.0, z: 0.5 } in Havana.<br/>
		/// </remarks>
		IVec3 AdvancedSssMat4Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 0 in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssEnable: 'Boolean' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: false in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		bool AdvancedSssEnable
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
		/// Profile7: 'SubSurfaceProfile' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { RadiusG: 0.563, ScatteringScale: 0.0015, Preset: 1, RadiusB: 0.355, TranslucencyBaseColorAmount: 0.0, TranslucencyScale: 1.0, RadiusR: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyMultiplier: 1.0, AutomaticThicknessEnable: false, TranslucencyEnable: false, ScatteringEnable: false } in Dingo_1.0.32.5, { TranslucencyBaseColorAmount: 0.0, Preset: 1, RadiusG: 0.563, RadiusB: 0.355, TranslucencyMultiplier: 1.0, TranslucencyShadowBias: 0.0, ScatteringSpikeAmount: 0.4, TranslucencyScale: 1.0, ScatteringScale: 0.0015, RadiusR: 1.0, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in FC26, { TranslucencyMultiplier: 1.0, Preset: 1, TranslucencyShadowBias: 0.0, TranslucencyBaseColorAmount: 0.0, RadiusG: 0.563, ScatteringScale: 0.0015, RadiusR: 1.0, TranslucencyScale: 1.0, ScatteringSpikeAmount: 0.4, RadiusB: 0.355, ScatteringEnable: false, AutomaticThicknessEnable: false, TranslucencyEnable: false } in Glacier.<br/>
		/// </remarks>
		ISubSurfaceProfile Profile7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat0EdgeShadow: 'Vec3' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Havana.<br/>
		/// </remarks>
		IVec3 AdvancedSssMat0EdgeShadow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat1EdgeShadow: 'Vec3' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Havana.<br/>
		/// </remarks>
		IVec3 AdvancedSssMat1EdgeShadow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat2EdgeShadow: 'Vec3' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Havana.<br/>
		/// </remarks>
		IVec3 AdvancedSssMat2EdgeShadow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat3EdgeShadow: 'Vec3' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Havana.<br/>
		/// </remarks>
		IVec3 AdvancedSssMat3EdgeShadow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat4EdgeShadow: 'Vec3' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.3, y: 0.2, z: 0.05 } in Havana.<br/>
		/// </remarks>
		IVec3 AdvancedSssMat4EdgeShadow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat0Blend: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.8 in Havana.<br/>
		/// </remarks>
		float AdvancedSssMat0Blend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat0SpecularShadow: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float AdvancedSssMat0SpecularShadow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat1Blend: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.8 in Havana.<br/>
		/// </remarks>
		float AdvancedSssMat1Blend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat1SpecularShadow: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float AdvancedSssMat1SpecularShadow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat2Blend: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.8 in Havana.<br/>
		/// </remarks>
		float AdvancedSssMat2Blend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat2SpecularShadow: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float AdvancedSssMat2SpecularShadow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat3Blend: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.8 in Havana.<br/>
		/// </remarks>
		float AdvancedSssMat3Blend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat3SpecularShadow: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float AdvancedSssMat3SpecularShadow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat4Blend: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float AdvancedSssMat4Blend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSssMat4SpecularShadow: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float AdvancedSssMat4SpecularShadow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
