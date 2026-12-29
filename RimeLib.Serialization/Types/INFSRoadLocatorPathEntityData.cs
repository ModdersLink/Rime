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
	/// NFSRoadLocatorPathEntityData, declared in Genesis, Havana, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Havana, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface INFSRoadLocatorPathEntityData :
		IEntityData
	{
		/// <remarks>
		/// HiddenShortcut: 'Boolean' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Default: false in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		bool HiddenShortcut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MetaGameShortcut: 'Boolean' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Default: true in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		bool MetaGameShortcut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Points: 'NFSRoadLocatorPathPoint[]' in Havana, Jupiter, NFS12.<br/>
		/// Flags: none in Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<INFSRoadLocatorPathPoint> Points
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
