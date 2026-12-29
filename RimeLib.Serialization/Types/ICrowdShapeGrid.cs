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
	/// CrowdShapeGrid, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ICrowdShapeGrid
	{
		/// <remarks>
		/// GridData: 'CompressedCrowdShapeGridData' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Default: { ValidGridCellRanges: null, ValidCellCount: 0, MinExtentsX: 0.0, AvgHeightY: 0.0, MaxExtentsZ: 0.0, CellCountZ: 0, MaxExtentsX: 0.0, CellCountX: 0, CellWidth: 0.0, MinExtentsZ: 0.0 } in Excalibur, FC25, FC26, Madden25, Madden26, Talladega, { ValidGridCellRanges: null, MaxExtentsZ: 0.0, AvgHeightY: 0.0, ValidCellCount: 0, CellCountX: 0, MinExtentsZ: 0.0, CellWidth: 0.0, MaxExtentsX: 0.0, CellCountZ: 0, MinExtentsX: 0.0 } in Glacier, { ValidGridCellRanges: null, CellWidth: 0.0, ValidCellCount: 0, MinExtentsZ: 0.0, AvgHeightY: 0.0, MaxExtentsZ: 0.0, MinExtentsX: 0.0, CellCountZ: 0, MaxExtentsX: 0.0, CellCountX: 0 } in Morrison, { ValidGridCellRanges: null, CellWidth: 0.0, AvgHeightY: 0.0, CellCountZ: 0, MaxExtentsX: 0.0, MinExtentsZ: 0.0, CellCountX: 0, MinExtentsX: 0.0, MaxExtentsZ: 0.0, ValidCellCount: 0 } in Roboto.<br/>
		/// </remarks>
		ICompressedCrowdShapeGridData GridData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GridShape: 'VectorShapeData' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IVectorShapeData? GridShape
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// firstValidCellTopLeftPos: 'Vec2' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Roboto, Talladega, { X: 0.0, Y: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec2 firstValidCellTopLeftPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
