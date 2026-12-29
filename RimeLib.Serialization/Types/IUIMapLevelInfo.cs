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
	/// UIMapLevelInfo, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IUIMapLevelInfo
	{
		/// <remarks>
		/// Regions: 'UIMapLevelRegionInfo[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IUIMapLevelRegionInfo> Regions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibilityTable: 'UIMapLevelLineVisibilityTable' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Entries: null } in Morrison.<br/>
		/// </remarks>
		IUIMapLevelLineVisibilityTable VisibilityTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lines: 'UIMapLevelFloorLineInfo[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IUIMapLevelFloorLineInfo> Lines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundMeshId: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint BackgroundMeshId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
