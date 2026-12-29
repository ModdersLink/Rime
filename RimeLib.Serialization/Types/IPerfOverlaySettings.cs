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
	/// PerfOverlaySettings, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPerfOverlaySettings :
		IDataContainer
	{
		/// <remarks>
		/// LegendDisplayFormat: 'UInt32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint LegendDisplayFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FcatWidth: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 20.0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FcatWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphGpuOffset: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float GraphGpuOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetResolutionScale: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float TargetResolutionScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphCpuOffset: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float GraphCpuOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphFrameOffset: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float GraphFrameOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FpsDisplayOffsetY: 'Int32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 50 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, 10 in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, 130 in PVZGW3.<br/>
		/// </remarks>
		int FpsDisplayOffsetY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawGraphMethod: 'UInt32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Warsaw, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint DrawGraphMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphStepOffset: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega, 4.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float GraphStepOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawFpsMethod: 'UInt32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Warsaw, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint DrawFpsMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FpsDisplayFormat: 'Int32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, 0 in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		int FpsDisplayFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphSimOffset: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float GraphSimOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PixelThroughputDisplayFormat: 'Int32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		int PixelThroughputDisplayFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphLatencyOffset: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float GraphLatencyOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FpsDisplayOffsetX: 'Int32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 10 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		int FpsDisplayOffsetX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FpsTimePeriod: 'Float32' in Beyond, Casablanca, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.5 in Beyond, Casablanca, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FpsTimePeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawFrameIndexSize: 'Float32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, AlwaysPersist | Blittable | Exposed | LayoutImmutable in Casablanca, Incom, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		float DrawFrameIndexSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphInputLatencyOffset: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float GraphInputLatencyOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphSnoopOffset: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float GraphSnoopOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FpsDisplayScale: 'Float32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, 3.0 in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		float FpsDisplayScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawGpuGraph: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool DrawGpuGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawFrameGraph: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool DrawFrameGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetFpsIs60: 'Boolean' in Beyond, Casablanca, DAI, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, DAI, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, DAI, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool TargetFpsIs60
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawGpu: 'Boolean' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, false in Contact.<br/>
		/// </remarks>
		bool DrawGpu
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawSim: 'Boolean' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, false in Contact.<br/>
		/// </remarks>
		bool DrawSim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrameFileLogEnable: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool FrameFileLogEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawCpuGraph: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool DrawCpuGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawInputLatencyGraph: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		bool DrawInputLatencyGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawSimGraph: 'Boolean' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool DrawSimGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FpsDisplayAlpha: 'UInt8' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 255 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		byte FpsDisplayAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawGraph: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool DrawGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawFps: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, false in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool DrawFps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawFcat: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool DrawFcat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawStepGraph: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		bool DrawStepGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawLatencyGraph: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		bool DrawLatencyGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawPixelThroughput: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool DrawPixelThroughput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawVblankGraph: 'Boolean' in Casablanca, Incom, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Casablanca, Incom, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool DrawVblankGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GpuProfilerEnable: 'Boolean' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: true in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		bool GpuProfilerEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FpsAverageWindow: 'Float32' in Contact.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Contact.<br/>
		/// Default: 0.5 in Contact.<br/>
		/// </remarks>
		float FpsAverageWindow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FpsRefreshPeriod: 'Float32' in Contact.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Contact.<br/>
		/// Default: 0.5 in Contact.<br/>
		/// </remarks>
		float FpsRefreshPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrameTimeSource: 'UInt32' in Contact, DAI, Genesis, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// Default: 0 in Contact, DAI, Genesis, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw.<br/>
		/// </remarks>
		uint FrameTimeSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetFps: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 60.0 in Contact.<br/>
		/// </remarks>
		float TargetFps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetFpsLow: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 50.0 in Contact.<br/>
		/// </remarks>
		float TargetFpsLow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetFpsSim: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 40.0 in Contact.<br/>
		/// </remarks>
		float TargetFpsSim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetFpsSimLow: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 30.0 in Contact.<br/>
		/// </remarks>
		float TargetFpsSimLow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetFpsGpu: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 60.0 in Contact.<br/>
		/// </remarks>
		float TargetFpsGpu
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetFpsGpuLow: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 50.0 in Contact.<br/>
		/// </remarks>
		float TargetFpsGpuLow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphVramOffset: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Kingston, Madden25.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		float GraphVramOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphGpuPowerOffset: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// </remarks>
		float GraphGpuPowerOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomTargetSimBadMax: 'Int32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: -1 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		int CustomTargetSimBadMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetCpuTimeMs: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 16.6 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float TargetCpuTimeMs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BudgetMarkersOffsetX: 'Int32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 10 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		int BudgetMarkersOffsetX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scale: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BudgetMarkersSize: 'Int32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 30 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		int BudgetMarkersSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphGpuVoltageOffset: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// </remarks>
		float GraphGpuVoltageOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ps5PowerTraceBufferCount: 'UInt32' in Dingo.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo.<br/>
		/// Default: 512 in Dingo.<br/>
		/// </remarks>
		uint Ps5PowerTraceBufferCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphGpuClockOffset: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// </remarks>
		float GraphGpuClockOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphGpuThermalOffset: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// </remarks>
		float GraphGpuThermalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BudgetMarkersOffsetY: 'Int32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 20 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		int BudgetMarkersOffsetY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetGpuTimeMs: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 16.6 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float TargetGpuTimeMs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSimTimeMs: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 16.6 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float TargetSimTimeMs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BudgetMarkersPersistence: 'Int32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		int BudgetMarkersPersistence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomTargetSimGoodMin: 'Int32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: -1 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		int CustomTargetSimGoodMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphWaitOnGpuOffset: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float GraphWaitOnGpuOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimLegendColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { r: 0, g: 0, b: 0, a: 255 } in Dingo, { red: 0, green: 0, blue: 0, Alpha: 255 } in Dingo_1.0.32.5, Glacier, { red: 0, green: 0, blue: 0, alpha: 255 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 SimLegendColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LatencyColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { r: 255, g: 0, b: 255, a: 255 } in Dingo, { red: 255, green: 0, blue: 255, Alpha: 255 } in Dingo_1.0.32.5, Glacier, { red: 255, green: 0, blue: 255, alpha: 255 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 LatencyColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GpuPowerColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25.<br/>
		/// Default: { r: 0, g: 128, b: 192, a: 255 } in Dingo, { red: 0, green: 128, blue: 192, Alpha: 255 } in Dingo_1.0.32.5, { red: 0, green: 128, blue: 192, alpha: 255 } in FC25, FC26.<br/>
		/// </remarks>
		IColor32 GpuPowerColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CpuColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { r: 255, g: 255, b: 0, a: 255 } in Dingo, { red: 255, green: 255, blue: 0, Alpha: 255 } in Dingo_1.0.32.5, Glacier, { red: 255, green: 255, blue: 0, alpha: 255 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 CpuColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GpuClockColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25.<br/>
		/// Default: { r: 128, g: 255, b: 192, a: 255 } in Dingo, { red: 128, green: 255, blue: 192, Alpha: 255 } in Dingo_1.0.32.5, { red: 128, green: 255, blue: 192, alpha: 255 } in FC25, FC26.<br/>
		/// </remarks>
		IColor32 GpuClockColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VRamColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { r: 254, g: 250, b: 210, a: 255 } in Dingo, { red: 254, green: 250, blue: 210, Alpha: 255 } in Dingo_1.0.32.5, Glacier, { red: 254, green: 250, blue: 210, alpha: 255 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 VRamColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { r: 127, g: 0, b: 0, a: 255 } in Dingo, { red: 127, green: 0, blue: 0, Alpha: 255 } in Dingo_1.0.32.5, Glacier, { red: 127, green: 0, blue: 0, alpha: 255 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 LineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitOnGpuColor: 'Color32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { r: 255, g: 144, b: 144, a: 255 } in Dingo, { red: 255, green: 144, blue: 144, Alpha: 255 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IColor32 WaitOnGpuColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnoopColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { r: 67, g: 127, b: 255, a: 255 } in Dingo, { red: 67, green: 127, blue: 255, Alpha: 255 } in Dingo_1.0.32.5, Glacier, { red: 67, green: 127, blue: 255, alpha: 255 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 SnoopColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GpuVoltageColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25.<br/>
		/// Default: { r: 64, g: 0, b: 192, a: 255 } in Dingo, { red: 64, green: 0, blue: 192, Alpha: 255 } in Dingo_1.0.32.5, { red: 64, green: 0, blue: 192, alpha: 255 } in FC25, FC26.<br/>
		/// </remarks>
		IColor32 GpuVoltageColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrameColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { r: 255, g: 160, b: 0, a: 255 } in Dingo, { red: 255, green: 160, blue: 0, Alpha: 255 } in Dingo_1.0.32.5, Glacier, { red: 255, green: 160, blue: 0, alpha: 255 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 FrameColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GpuLegendColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { r: 0, g: 0, b: 0, a: 255 } in Dingo, { red: 0, green: 0, blue: 0, Alpha: 255 } in Dingo_1.0.32.5, Glacier, { red: 0, green: 0, blue: 0, alpha: 255 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 GpuLegendColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GpuColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { r: 0, g: 255, b: 0, a: 255 } in Dingo, { red: 0, green: 255, blue: 0, Alpha: 255 } in Dingo_1.0.32.5, Glacier, { red: 0, green: 255, blue: 0, alpha: 255 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 GpuColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { r: 255, g: 128, b: 0, a: 255 } in Dingo, { red: 255, green: 128, blue: 0, Alpha: 255 } in Dingo_1.0.32.5, Glacier, { red: 255, green: 128, blue: 0, alpha: 255 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 SimColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VRamBudgetColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { r: 254, g: 120, b: 120, a: 255 } in Dingo, { red: 254, green: 120, blue: 120, Alpha: 255 } in Dingo_1.0.32.5, Glacier, { red: 254, green: 120, blue: 120, alpha: 255 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 VRamBudgetColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputLatencyColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { r: 254, g: 80, b: 0, a: 255 } in Dingo, { red: 254, green: 80, blue: 0, Alpha: 255 } in Dingo_1.0.32.5, Glacier, { red: 254, green: 80, blue: 0, alpha: 255 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 InputLatencyColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StepColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { r: 0, g: 255, b: 255, a: 255 } in Dingo, { red: 0, green: 255, blue: 255, Alpha: 255 } in Dingo_1.0.32.5, Glacier, { red: 0, green: 255, blue: 255, alpha: 255 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 StepColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CpuLegendColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { r: 0, g: 0, b: 0, a: 255 } in Dingo, { red: 0, green: 0, blue: 0, Alpha: 255 } in Dingo_1.0.32.5, Glacier, { red: 0, green: 0, blue: 0, alpha: 255 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 CpuLegendColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineDarkColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { r: 63, g: 0, b: 0, a: 255 } in Dingo, { red: 63, green: 0, blue: 0, Alpha: 255 } in Dingo_1.0.32.5, Glacier, { red: 63, green: 0, blue: 0, alpha: 255 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IColor32 LineDarkColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GpuThermalColor: 'Color32' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25.<br/>
		/// Default: { r: 128, g: 255, b: 64, a: 255 } in Dingo, { red: 128, green: 255, blue: 64, Alpha: 255 } in Dingo_1.0.32.5, { red: 128, green: 255, blue: 64, alpha: 255 } in FC25, FC26.<br/>
		/// </remarks>
		IColor32 GpuThermalColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundColor: 'Color32' in Dingo.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo.<br/>
		/// Default: { r: 4, g: 4, b: 4, a: 192 } in Dingo.<br/>
		/// </remarks>
		IColor32 BackgroundColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawVramGraph: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Kingston, Madden25.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		bool DrawVramGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawGpuPowerGraph: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// </remarks>
		bool DrawGpuPowerGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawGpuVoltageGraph: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// </remarks>
		bool DrawGpuVoltageGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawWaitOnGpuGraph: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool DrawWaitOnGpuGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClampGraph: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		bool ClampGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawBackground: 'Boolean' in Dingo.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool DrawBackground
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSimIs60: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool TargetSimIs60
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowPS5PowerGraph: 'Boolean' in Dingo.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool AllowPS5PowerGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawGpuClockGraph: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// </remarks>
		bool DrawGpuClockGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawSelectedTier: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool DrawSelectedTier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResolutionBasedScaling: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		bool ResolutionBasedScaling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawGpuThermalGraph: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// </remarks>
		bool DrawGpuThermalGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawBudgetMarkers: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		bool DrawBudgetMarkers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetRenderFpsIs60: 'Boolean' in Excalibur, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Morrison.<br/>
		/// Default: true in Excalibur, false in Morrison.<br/>
		/// </remarks>
		bool TargetRenderFpsIs60
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSimFpsIs60: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: true in Excalibur.<br/>
		/// </remarks>
		bool TargetSimFpsIs60
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawTargetFpsLine: 'UInt32' in Havana.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		uint DrawTargetFpsLine
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphPos: 'Vec2' in Havana, Warsaw.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: { x: -1.0, y: -1.0 } in Havana, Warsaw.<br/>
		/// </remarks>
		IVec2 GraphPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawFrameFileLogTime: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool DrawFrameFileLogTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetBandwidthSent: 'UInt32' in Incom.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Incom.<br/>
		/// Default: 5120 in Incom.<br/>
		/// </remarks>
		uint TargetBandwidthSent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetBandwidthReceived: 'UInt32' in Incom.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Incom.<br/>
		/// Default: 5120 in Incom.<br/>
		/// </remarks>
		uint TargetBandwidthReceived
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighWatermarkBandwidthSent: 'UInt32' in Incom.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Incom.<br/>
		/// Default: 10240 in Incom.<br/>
		/// </remarks>
		uint HighWatermarkBandwidthSent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighWatermarkBandwidthReceived: 'UInt32' in Incom.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Incom.<br/>
		/// Default: 10240 in Incom.<br/>
		/// </remarks>
		uint HighWatermarkBandwidthReceived
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FpsThresholdHigh: 'Float32' in Incom.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Incom.<br/>
		/// Default: 65.0 in Incom.<br/>
		/// </remarks>
		float FpsThresholdHigh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FpsThresholdLow: 'Float32' in Incom.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Incom.<br/>
		/// Default: 60.0 in Incom.<br/>
		/// </remarks>
		float FpsThresholdLow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GpuThresholdHigh: 'Float32' in Incom.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Incom.<br/>
		/// Default: 65.0 in Incom.<br/>
		/// </remarks>
		float GpuThresholdHigh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GpuThresholdLow: 'Float32' in Incom.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Incom.<br/>
		/// Default: 60.0 in Incom.<br/>
		/// </remarks>
		float GpuThresholdLow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimThresholdHigh: 'Float32' in Incom.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Incom.<br/>
		/// Default: 29.99 in Incom.<br/>
		/// </remarks>
		float SimThresholdHigh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimThresholdLow: 'Float32' in Incom.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Incom.<br/>
		/// Default: 14.99 in Incom.<br/>
		/// </remarks>
		float SimThresholdLow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AudioThresholdWarning: 'Float32' in Incom.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Incom.<br/>
		/// Default: 0.85 in Incom.<br/>
		/// </remarks>
		float AudioThresholdWarning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ICareAboutConsolePerformance: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool ICareAboutConsolePerformance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientSent: 'Boolean' in Incom.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool ClientSent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientRecv: 'Boolean' in Incom.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool ClientRecv
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverviewWarningGBufferMin: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 3.5 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverviewWarningGBufferMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverviewWarningGBufferMax: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 4.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverviewWarningGBufferMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverviewWarningLightingMin: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 3.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverviewWarningLightingMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverviewWarningLightingMax: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 3.5 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverviewWarningLightingMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverviewWarningShadowsMin: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 2.25 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverviewWarningShadowsMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverviewWarningShadowsMax: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 2.75 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverviewWarningShadowsMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverviewWarningTranspMin: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 2.2 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverviewWarningTranspMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverviewWarningTranspMax: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 2.5 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverviewWarningTranspMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverviewWarningGpuEmitterMin: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0.75 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverviewWarningGpuEmitterMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverviewWarningGpuEmitterMax: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1.25 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverviewWarningGpuEmitterMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverviewWarningOtherMin: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 4.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverviewWarningOtherMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverviewWarningOtherMax: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 5.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverviewWarningOtherMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawOverview: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool DrawOverview
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverviewWarningVolumetricsMin: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.5 in PVZGW3.<br/>
		/// </remarks>
		float OverviewWarningVolumetricsMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawGameClock: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string DrawGameClock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverviewWarningVolumetricsMax: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float OverviewWarningVolumetricsMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawSystemTime: 'Boolean' in PVZGW3.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool DrawSystemTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrameFileLogIncludeWallTime: 'Boolean' in Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Whiteshark.<br/>
		/// Default: false in Whiteshark.<br/>
		/// </remarks>
		bool FrameFileLogIncludeWallTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
