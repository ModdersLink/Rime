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
	/// RasterQuadtreeData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IRasterQuadtreeData :
		IAsset
	{
		/// <remarks>
		/// OverlayDatas: 'RasterOverlayData[]' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IList<IRasterOverlayData?> OverlayDatas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootNode: 'RasterQuadtreeNodeData' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IRasterQuadtreeNodeData? RootNode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RasterId: 'UInt32' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		uint RasterId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TileSamplesPerNodeSide: 'UInt32' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		uint TileSamplesPerNodeSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SampleCenter: 'SampleCenter' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		SampleCenter SampleCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataSamplesPerNodeSide: 'UInt32' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		uint DataSamplesPerNodeSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
