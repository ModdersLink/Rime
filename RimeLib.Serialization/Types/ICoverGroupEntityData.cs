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
	/// CoverGroupEntityData, declared in Casablanca, Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ICoverGroupEntityData :
		IEntityData
	{
		/// <remarks>
		/// Grid: 'CoverGridData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { MinX: 0, MinY: 0, MinZ: 0, MaxX: 0, MaxY: 0, MaxZ: 0, Cells: null, CellSizeX: 0, CellSizeZ: 0, CellCountX: 0, CellCountZ: 0 } in Casablanca.<br/>
		/// </remarks>
		ICoverGridData Grid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Covers: 'CoverData[]' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<ICoverData> Covers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
