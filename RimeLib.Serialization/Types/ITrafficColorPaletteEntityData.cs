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
	/// TrafficColorPaletteEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface ITrafficColorPaletteEntityData :
		IEntityData
	{
		/// <remarks>
		/// PaletteEntries: 'TrafficColorPaletteEntry[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ITrafficColorPaletteEntry> PaletteEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
