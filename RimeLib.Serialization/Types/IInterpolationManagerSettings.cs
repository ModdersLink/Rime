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
	/// InterpolationManagerSettings, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IInterpolationManagerSettings :
		IDataContainer
	{
		/// <summary>
		/// The type of InterpolationManagerSettings.TimeNudgeCalculator, which differs between games.
		/// </summary>
		/// <remarks>
		/// TimeNudgeCalculatorType: 'TimeNudgeCalculatorType' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union TimeNudgeCalculatorUnion(TimeNudgeCalculatorType, int);

		/// <remarks>
		/// DefaultTimeNudgeSettings: 'TimeNudgeSettings' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { TimeNudgeBias: 0.0, TimeNudge: 0.0, AutomaticTimeNudge: true } in Beyond, Excalibur, FC25, FC26, { TimeNudgeMax: 2.0, TimeNudgeMin: 0.0, TimeNudge: 0.0, TimeNudgeBias: 0.0, SimTickDivergenceCompensationLimit: 1.5, AutomaticTimeNudge: true, EnableTimeCorrection: true } in Dingo, { TimeNudgeMin: 0.0, TimeNudgeMax: 2.0, TimeNudgeBias: 0.0, TimeNudge: 0.0, AutomaticTimeNudge: true, EnableTimeCorrection: true } in Dingo_1.0.32.5, { TimeNudgeBias: 0.0, TimeNudgeMax: 2.0, TimeNudge: 0.0, TimeNudgeMin: 0.0, EnableTimeCorrection: true, AutomaticTimeNudge: true } in Glacier, { TimeNudgeBias: 0.0, TimeNudge: 0.0, SimTickDivergenceCompensation: true, AutomaticTimeNudge: true } in Kingston, { TimeNudge: 0.0, TimeNudgeBias: 0.0, AutomaticTimeNudge: true } in Morrison.<br/>
		/// </remarks>
		ITimeNudgeSettings DefaultTimeNudgeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemorySocketTimeNudgeSettings: 'TimeNudgeSettings' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { TimeNudgeBias: 0.0, TimeNudge: 0.06667, AutomaticTimeNudge: true } in Beyond, Excalibur, FC25, FC26, { TimeNudgeMax: 2.0, TimeNudgeMin: 0.0, TimeNudge: 0.06667, TimeNudgeBias: 0.0, SimTickDivergenceCompensationLimit: 1.5, AutomaticTimeNudge: true, EnableTimeCorrection: false } in Dingo, { TimeNudgeMin: 0.0, TimeNudgeMax: 2.0, TimeNudgeBias: 0.0, TimeNudge: 0.06667, AutomaticTimeNudge: true, EnableTimeCorrection: false } in Dingo_1.0.32.5, { TimeNudgeBias: 0.0, TimeNudgeMax: 2.0, TimeNudge: 0.06667, TimeNudgeMin: 0.0, EnableTimeCorrection: false, AutomaticTimeNudge: true } in Glacier, { TimeNudgeBias: 0.0, TimeNudge: 0.06667, SimTickDivergenceCompensation: false, AutomaticTimeNudge: true } in Kingston, { TimeNudge: 0.06667, TimeNudgeBias: 0.0, AutomaticTimeNudge: true } in Morrison.<br/>
		/// </remarks>
		ITimeNudgeSettings MemorySocketTimeNudgeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SinglePlayerTimeNudgeSettings: 'TimeNudgeSettings' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { TimeNudgeBias: 0.0, TimeNudge: 0.06667, AutomaticTimeNudge: true } in Beyond, Excalibur, FC25, FC26, { TimeNudgeMax: 2.0, TimeNudgeMin: 0.0, TimeNudge: 0.06667, TimeNudgeBias: 0.0, SimTickDivergenceCompensationLimit: 1.5, AutomaticTimeNudge: true, EnableTimeCorrection: false } in Dingo, { TimeNudgeMin: 0.0, TimeNudgeMax: 2.0, TimeNudgeBias: 0.0, TimeNudge: 0.06667, AutomaticTimeNudge: true, EnableTimeCorrection: false } in Dingo_1.0.32.5, { TimeNudgeBias: 0.0, TimeNudgeMax: 2.0, TimeNudge: 0.06667, TimeNudgeMin: 0.0, EnableTimeCorrection: false, AutomaticTimeNudge: true } in Glacier, { TimeNudgeBias: 0.0, TimeNudge: 0.06667, SimTickDivergenceCompensation: false, AutomaticTimeNudge: true } in Kingston, { TimeNudge: 0.06667, TimeNudgeBias: 0.0, AutomaticTimeNudge: true } in Morrison.<br/>
		/// </remarks>
		ITimeNudgeSettings SinglePlayerTimeNudgeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgeCalculator: 'TimeNudgeCalculatorType' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -911468186 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		TimeNudgeCalculatorUnion TimeNudgeCalculator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDConstKPos: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 3.0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, 2.0 in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TimeNudgePIDConstKPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDConstTDPos: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.007 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, 0.025 in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TimeNudgePIDConstTDPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDLatencyTol: 'Float32' in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Walrus, Warsaw, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.01 in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// </remarks>
		float TimeNudgePIDLatencyTol
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDConstTDNeg: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.003 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, 0.0125 in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TimeNudgePIDConstTDNeg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDConstTIPos: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.2 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TimeNudgePIDConstTIPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AveragePacketSampleCount: 'Int32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 30 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark, 60 in Casablanca, Tunguska.<br/>
		/// </remarks>
		int AveragePacketSampleCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDMaxChangePerSec: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.9 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TimeNudgePIDMaxChangePerSec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDConstKNeg: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, 0.5 in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TimeNudgePIDConstKNeg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDConstTINeg: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.2 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TimeNudgePIDConstTINeg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDPacketDeltaTimeTol: 'Float32' in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.01 in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TimeNudgePIDPacketDeltaTimeTol
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PIDMissingPacketTime: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 0.2 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float PIDMissingPacketTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PIDMissingPacketCorrTimer: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float PIDMissingPacketCorrTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterpolationBias: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.002 in Casablanca.<br/>
		/// </remarks>
		float InterpolationBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWeightedDeviation: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool UseWeightedDeviation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDIncreaseDueToMissingPacket: 'Float32' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: 0.2 in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TimeNudgePIDIncreaseDueToMissingPacket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTimeNudgePIDRegulator: 'Boolean' in Contact, DAI, Genesis, PVZGW1, PVZGW2, Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, PVZGW1, PVZGW2, Pamplona.<br/>
		/// Default: true in Contact, DAI, Genesis, PVZGW1, PVZGW2, Pamplona.<br/>
		/// </remarks>
		bool EnableTimeNudgePIDRegulator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDIntegralLimitNeg: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 6.0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float TimeNudgePIDIntegralLimitNeg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDClientServerDeltaTimeTol: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.01 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float TimeNudgePIDClientServerDeltaTimeTol
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDIntegralLimitPos: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 6.0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float TimeNudgePIDIntegralLimitPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContinuousNudgeInitialization: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool ContinuousNudgeInitialization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseExternalNudge: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool UseExternalNudge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDConstKNegHF: 'Float32' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 1.5 in Havana, Warsaw.<br/>
		/// </remarks>
		float TimeNudgePIDConstKNegHF
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDMaxChangePerSecHFScale: 'Float32' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 0.03 in Havana, Warsaw.<br/>
		/// </remarks>
		float TimeNudgePIDMaxChangePerSecHFScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgePIDMaxChangeDeltaScale: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0.1 in Whiteshark.<br/>
		/// </remarks>
		float TimeNudgePIDMaxChangeDeltaScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableJobs: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: false in Whiteshark.<br/>
		/// </remarks>
		bool EnableJobs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableImmediateStates: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: true in Whiteshark.<br/>
		/// </remarks>
		bool EnableImmediateStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
