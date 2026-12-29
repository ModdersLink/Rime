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
	/// RasterQuadtreeNodeData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IRasterQuadtreeNodeData :
		IDataContainer
	{
		/// <remarks>
		/// Children: 'RasterQuadtreeNodeData[]' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IList<IRasterQuadtreeNodeData?> Children
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RasterFile: 'FileRef' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		FileRef RasterFile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldCoverage: 'RectangularCoverageData' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Morrison.<br/>
		/// Default: { Min: { x: 0.0, y: 0.0 }, Max: { x: 0.0, y: 0.0 } } in Beyond, Excalibur, { Max: { x: 0.0, y: 0.0 }, Min: { x: 0.0, y: 0.0 } } in Morrison.<br/>
		/// </remarks>
		IRectangularCoverageData WorldCoverage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
