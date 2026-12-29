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
	/// StreamerStateInfo, declared in Genesis, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, NFS12.<br/>
	/// </remarks>
	public interface IStreamerStateInfo :
		IDataContainer
	{
		/// <remarks>
		/// Position: 'Vec2' in Genesis, NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, NFS12.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Genesis, NFS12.<br/>
		/// </remarks>
		IVec2 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAheadPoint: 'Vec2' in Genesis, NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, NFS12.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Genesis, NFS12.<br/>
		/// </remarks>
		IVec2 LookAheadPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadedSectionNames: 'CString[]' in Genesis, NFS12.<br/>
		/// Flags: none in Genesis, NFS12.<br/>
		/// </remarks>
		IList<string> LoadedSectionNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnloadingSectionNames: 'CString[]' in Genesis, NFS12.<br/>
		/// Flags: none in Genesis, NFS12.<br/>
		/// </remarks>
		IList<string> UnloadingSectionNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionLoadingSectionNames: 'CString[]' in Genesis, NFS12.<br/>
		/// Flags: none in Genesis, NFS12.<br/>
		/// </remarks>
		IList<string> PositionLoadingSectionNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAheadLoadingSectionNames: 'CString[]' in Genesis, NFS12.<br/>
		/// Flags: none in Genesis, NFS12.<br/>
		/// </remarks>
		IList<string> LookAheadLoadingSectionNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsLookAhead: 'Boolean' in Genesis, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, NFS12.<br/>
		/// Default: false in Genesis, NFS12.<br/>
		/// </remarks>
		bool IsLookAhead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
