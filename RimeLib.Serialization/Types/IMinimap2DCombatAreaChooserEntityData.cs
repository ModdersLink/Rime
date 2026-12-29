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
	/// Minimap2DCombatAreaChooserEntityData, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface IMinimap2DCombatAreaChooserEntityData :
		IGameEntityData
	{
		/// <remarks>
		/// DummyLines: 'LineSegment[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<ILineSegment> DummyLines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
