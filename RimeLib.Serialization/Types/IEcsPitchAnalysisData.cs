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
	/// EcsPitchAnalysisData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26.<br/>
	/// </remarks>
	public interface IEcsPitchAnalysisData
	{
		/// <remarks>
		/// HexGridData: 'CustomGridData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { VectorShapeData: null, RowsCount: 0, ColumnsCount: 0 } in FC26.<br/>
		/// </remarks>
		ICustomGridData HexGridData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapName: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: "" in FC26.<br/>
		/// </remarks>
		string MapName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorArrayUHL: 'ColorRgb' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { R: 0.0, G: 0.0, B: 0.0, MetaData: 1 } in FC26.<br/>
		/// </remarks>
		IColorRgb ColorArrayUHL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchRotation: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int PitchRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchVisible: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool PitchVisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
